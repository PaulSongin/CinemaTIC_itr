namespace MovieShowcase.Api.Services.Trailers;

public interface ITrailerAssetCatalog
{
    IReadOnlyList<string> GetClipIds();
    IReadOnlyList<string> GetAudioTrackIds();
    string? ResolveClipPath(string clipId);
    string? ResolveThumbnailPath(string clipId);
    string? ResolveAudioPath(string audioTrackId);
}

public sealed class DiskTrailerAssetCatalog : ITrailerAssetCatalog
{
    private static readonly string[] VideoExtensions = [".mp4", ".webm", ".mov", ".mkv"];
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AudioExtensions = [".mp3", ".wav", ".m4a", ".ogg"];

    private readonly Dictionary<string, string> _clips = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _thumbnails = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _audio = new(StringComparer.OrdinalIgnoreCase);
    private readonly IReadOnlyList<string> _clipIds;
    private readonly IReadOnlyList<string> _audioIds;

    public DiskTrailerAssetCatalog(IWebHostEnvironment env)
        : this(Path.Combine(env.ContentRootPath, "Assets"))
    {
    }

    public DiskTrailerAssetCatalog(string assetsRoot)
    {
        LoadFiles(Path.Combine(assetsRoot, "Clips"), VideoExtensions, _clips);
        LoadFiles(Path.Combine(assetsRoot, "Thumbnails"), ImageExtensions, _thumbnails);
        LoadFiles(Path.Combine(assetsRoot, "Audio"), AudioExtensions, _audio);

        _clipIds = _clips.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
        _audioIds = _audio.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public IReadOnlyList<string> GetClipIds() => _clipIds;
    public IReadOnlyList<string> GetAudioTrackIds() => _audioIds;

    public string? ResolveClipPath(string clipId) =>
        _clips.TryGetValue(clipId, out var path) ? path : null;

    public string? ResolveThumbnailPath(string clipId) =>
        _thumbnails.TryGetValue(clipId, out var path) ? path : null;

    public string? ResolveAudioPath(string audioTrackId) =>
        _audio.TryGetValue(audioTrackId, out var path) ? path : null;

    private static void LoadFiles(string dir, string[] extensions, Dictionary<string, string> target)
    {
        if (!Directory.Exists(dir)) return;

        foreach (var file in Directory.EnumerateFiles(dir))
        {
            var ext = Path.GetExtension(file);
            if (extensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
            {
                var id = Path.GetFileNameWithoutExtension(file);
                target[id] = file;
            }
        }
    }
}
