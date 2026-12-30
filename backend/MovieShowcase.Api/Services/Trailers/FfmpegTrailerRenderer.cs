using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using CliWrap;
using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services.Trailers;

public interface ITrailerRenderer
{
    Task<string?> RenderVideoAsync(TrailerManifest manifest, CancellationToken cancellationToken = default);
    Task<string?> RenderPosterAsync(TrailerManifest manifest, CancellationToken cancellationToken = default);
}

public sealed class FfmpegTrailerRenderer : ITrailerRenderer
{
    private static readonly string[] FontCandidates =
    [
        @"C:\Windows\Fonts\arial.ttf",
        @"C:\Windows\Fonts\segoeui.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf"
    ];

    private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new(StringComparer.OrdinalIgnoreCase);
    private readonly IFfmpegProbe _ffmpegProbe;
    private readonly ITrailerAssetCatalog _assetCatalog;
    private readonly ITrailerCache _cache;
    private readonly ILogger<FfmpegTrailerRenderer> _logger;

    public FfmpegTrailerRenderer(
        IFfmpegProbe ffmpegProbe,
        ITrailerAssetCatalog assetCatalog,
        ITrailerCache cache,
        ILogger<FfmpegTrailerRenderer> logger)
    {
        _ffmpegProbe = ffmpegProbe;
        _assetCatalog = assetCatalog;
        _cache = cache;
        _logger = logger;
    }

    public async Task<string?> RenderVideoAsync(TrailerManifest manifest, CancellationToken cancellationToken = default)
    {
        var outputPath = _cache.GetVideoPath(manifest.SeedKey);
        if (_cache.VideoExists(manifest.SeedKey))
        {
            return outputPath;
        }

        if (!await _ffmpegProbe.IsAvailableAsync(cancellationToken))
        {
            return null;
        }

        var gate = _locks.GetOrAdd(manifest.SeedKey, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            // Re-check after acquiring lock in case another request already finished rendering.
            if (_cache.VideoExists(manifest.SeedKey))
            {
                return outputPath;
            }

            var clipPaths = manifest.ClipIds
                .Select(_assetCatalog.ResolveClipPath)
                .Where(p => p is not null)
                .Cast<string>()
                .ToList();

            if (clipPaths.Count == 0)
            {
                return null;
            }

            var tempPath = $"{outputPath}.{Guid.NewGuid():N}.part.mp4";
            var audioPath = _assetCatalog.ResolveAudioPath(manifest.AudioTrackId);
            var perClipDuration = Math.Max(2.0, manifest.DurationSeconds / (double)clipPaths.Count);
            var escapedTitle = EscapeDrawText(manifest.Title);
            var escapedTagline = EscapeDrawText(manifest.Tagline);
            var fontOption = BuildFontOption();

            var args = new List<string> { "-y" };
            foreach (var clip in clipPaths)
            {
                args.AddRange(["-stream_loop", "-1", "-t", perClipDuration.ToString("0.00", CultureInfo.InvariantCulture), "-i", clip]);
            }

            if (audioPath is not null)
            {
                args.AddRange(["-stream_loop", "-1", "-i", audioPath]);
            }

            // 854x480 + ultrafast + fastdecode keeps software encoding fast on low-CPU containers (e.g. Render Free).
            var filterInputs = string.Join(
                "",
                Enumerable.Range(0, clipPaths.Count).Select(i => $"[{i}:v]scale=854:480:force_original_aspect_ratio=increase,crop=854:480,setsar=1[v{i}];"));
            var concatInputs = string.Join("", Enumerable.Range(0, clipPaths.Count).Select(i => $"[v{i}]"));
            var eqFilter = BuildColorGradeFilter(manifest.ColorGradePreset);
            var drawText =
                $"drawtext={fontOption}text='{escapedTitle}':fontcolor=white:fontsize=38:x=(w-text_w)/2:y=(h-text_h)/2-14:box=1:boxcolor=black@0.45:boxborderw=10," +
                $"drawtext={fontOption}text='{escapedTagline}':fontcolor=white@0.9:fontsize=18:x=(w-text_w)/2:y=(h-text_h)/2+34";

            var filterComplex = $"{filterInputs}{concatInputs}concat=n={clipPaths.Count}:v=1:a=0,{eqFilter},{drawText}[vout]";
            args.AddRange(["-filter_complex", filterComplex, "-map", "[vout]"]);

            if (audioPath is not null)
            {
                args.AddRange(["-map", $"{clipPaths.Count}:a:0", "-shortest", "-c:a", "aac", "-b:a", "96k"]);
            }

            args.AddRange([
                "-t", manifest.DurationSeconds.ToString(CultureInfo.InvariantCulture),
                "-c:v", "libx264",
                "-preset", "ultrafast",
                "-tune", "fastdecode",
                "-crf", "28",
                "-pix_fmt", "yuv420p",
                "-movflags", "+faststart",
                tempPath
            ]);

            var stderr = new StringBuilder();
            var result = await Cli.Wrap("ffmpeg")
                .WithArguments(args)
                .WithStandardErrorPipe(PipeTarget.ToStringBuilder(stderr))
                .WithValidation(CommandResultValidation.None)
                .ExecuteAsync(cancellationToken);

            if (result.ExitCode != 0 || !File.Exists(tempPath))
            {
                TryDelete(tempPath);
                _logger.LogWarning("FFmpeg video render failed (exit {ExitCode}): {Stderr}", result.ExitCode, stderr.ToString());
                return null;
            }

            File.Move(tempPath, outputPath, overwrite: true);
            return outputPath;
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<string?> RenderPosterAsync(TrailerManifest manifest, CancellationToken cancellationToken = default)
    {
        var posterPath = _cache.GetPosterPath(manifest.SeedKey);
        if (_cache.PosterExists(manifest.SeedKey))
        {
            return posterPath;
        }

        // Never kick off a full video encode just for a poster — fall back to instant SVG when video isn't cached yet.
        if (!_cache.VideoExists(manifest.SeedKey))
        {
            return null;
        }

        var videoPath = _cache.GetVideoPath(manifest.SeedKey);
        var stderr = new StringBuilder();
        var result = await Cli.Wrap("ffmpeg")
            .WithArguments(["-y", "-ss", "00:00:01.000", "-i", videoPath, "-frames:v", "1", "-q:v", "4", posterPath])
            .WithStandardErrorPipe(PipeTarget.ToStringBuilder(stderr))
            .WithValidation(CommandResultValidation.None)
            .ExecuteAsync(cancellationToken);

        if (result.ExitCode != 0 || !File.Exists(posterPath))
        {
            _logger.LogWarning("FFmpeg poster render failed (exit {ExitCode}): {Stderr}", result.ExitCode, stderr.ToString());
            return null;
        }

        return posterPath;
    }

    private static string BuildFontOption()
    {
        var font = FontCandidates.FirstOrDefault(File.Exists);
        if (font is null) return string.Empty;

        var escaped = font.Replace('\\', '/').Replace(":", "\\:");
        return $"fontfile='{escaped}':";
    }

    private static string BuildColorGradeFilter(string preset) => preset switch
    {
        "noir-cyan" => "eq=contrast=1.18:saturation=0.55:brightness=-0.04",
        "amber-teal" => "eq=contrast=1.12:saturation=1.15",
        "crimson-dusk" => "eq=contrast=1.14:saturation=1.08:brightness=-0.02",
        "emerald-mist" => "eq=contrast=1.06:saturation=0.88",
        "vintage-kodak" => "eq=contrast=1.08:saturation=0.92:brightness=0.02",
        _ => "eq=contrast=1.10:saturation=0.85"
    };

    private static string EscapeDrawText(string text) =>
        text.Replace("\\", "\\\\").Replace(":", "\\:").Replace("'", "\\'").Replace("%", "\\%");

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch
        {
            // ignore cleanup errors
        }
    }
}
