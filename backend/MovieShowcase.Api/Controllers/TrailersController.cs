using Microsoft.AspNetCore.Mvc;
using MovieShowcase.Api.Models;
using MovieShowcase.Api.Services;
using MovieShowcase.Api.Services.Trailers;

namespace MovieShowcase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TrailersController : ControllerBase
{
    private readonly IMovieGeneratorService _movieGenerator;
    private readonly ILocaleProvider _localeProvider;
    private readonly IFfmpegProbe _ffmpegProbe;
    private readonly ITrailerAssetCatalog _assetCatalog;
    private readonly ITrailerRenderer _trailerRenderer;
    private readonly ISvgPosterGenerator _svgPosterGenerator;

    public TrailersController(
        IMovieGeneratorService movieGenerator,
        ILocaleProvider localeProvider,
        IFfmpegProbe ffmpegProbe,
        ITrailerAssetCatalog assetCatalog,
        ITrailerRenderer trailerRenderer,
        ISvgPosterGenerator svgPosterGenerator)
    {
        _movieGenerator = movieGenerator;
        _localeProvider = localeProvider;
        _ffmpegProbe = ffmpegProbe;
        _assetCatalog = assetCatalog;
        _trailerRenderer = trailerRenderer;
        _svgPosterGenerator = svgPosterGenerator;
    }

    [HttpGet("status")]
    public async Task<ActionResult<TrailerStatusResponse>> GetStatus(CancellationToken cancellationToken)
    {
        var ffmpegAvailable = await _ffmpegProbe.IsAvailableAsync(cancellationToken);
        var clips = _assetCatalog.GetClipIds();
        var audio = _assetCatalog.GetAudioTrackIds();

        return Ok(new TrailerStatusResponse(
            FfmpegAvailable: ffmpegAvailable,
            ClipAssetsCount: clips.Count,
            AudioAssetsCount: audio.Count,
            VideoRenderingReady: ffmpegAvailable && clips.Count > 0,
            ClipIds: clips,
            AudioTrackIds: audio));
    }

    [HttpGet("poster")]
    public async Task<IActionResult> GetPoster(
        [FromQuery] string? region,
        [FromQuery] string? seed,
        [FromQuery] int index = 1,
        CancellationToken cancellationToken = default)
    {
        var resolved = ResolveItem(region, seed, index);
        if (resolved is null)
        {
            return BadRequest(new { error = $"Unsupported region '{region}'." });
        }

        var jpgPath = await _trailerRenderer.RenderPosterAsync(resolved.TrailerManifest, cancellationToken);
        if (jpgPath is not null && System.IO.File.Exists(jpgPath))
        {
            return PhysicalFile(jpgPath, "image/jpeg");
        }

        if (resolved.TrailerManifest.ClipIds.Count > 0)
        {
            var thumbPath = _assetCatalog.ResolveThumbnailPath(resolved.TrailerManifest.ClipIds[0]);
            if (thumbPath is not null && System.IO.File.Exists(thumbPath))
            {
                Response.Headers.CacheControl = "public, max-age=86400";
                return PhysicalFile(thumbPath, "image/jpeg");
            }
        }

        var svg = _svgPosterGenerator.GenerateSvg(resolved.TrailerManifest, resolved.Genre, resolved.Year);
        return Content(svg, "image/svg+xml; charset=utf-8");
    }

    [HttpGet("clip/{clipId}")]
    public IActionResult GetClip(string clipId)
    {
        var path = _assetCatalog.ResolveClipPath(clipId);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound(new { error = $"Clip '{clipId}' not found." });
        }

        Response.Headers.CacheControl = "public, max-age=86400";
        return PhysicalFile(path, "video/mp4", enableRangeProcessing: true);
    }

    [HttpGet("clip-thumb/{clipId}")]
    public IActionResult GetClipThumbnail(string clipId)
    {
        var path = _assetCatalog.ResolveThumbnailPath(clipId);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound(new { error = $"Thumbnail '{clipId}' not found." });
        }

        Response.Headers.CacheControl = "public, max-age=86400";
        return PhysicalFile(path, "image/jpeg");
    }

    [HttpGet("audio/{audioTrackId}")]
    public IActionResult GetAudio(string audioTrackId)
    {
        var path = _assetCatalog.ResolveAudioPath(audioTrackId);
        if (path is null || !System.IO.File.Exists(path))
        {
            return NotFound(new { error = $"Audio track '{audioTrackId}' not found." });
        }

        Response.Headers.CacheControl = "public, max-age=86400";
        return PhysicalFile(path, "audio/mpeg", enableRangeProcessing: true);
    }

    [HttpGet("video")]
    public async Task<IActionResult> GetVideo(
        [FromQuery] string? region,
        [FromQuery] string? seed,
        [FromQuery] int index = 1,
        CancellationToken cancellationToken = default)
    {
        var resolved = ResolveItem(region, seed, index);
        if (resolved is null)
        {
            return BadRequest(new { error = $"Unsupported region '{region}'." });
        }

        var mp4Path = await _trailerRenderer.RenderVideoAsync(resolved.TrailerManifest, cancellationToken);
        if (mp4Path is not null && System.IO.File.Exists(mp4Path))
        {
            return PhysicalFile(mp4Path, "video/mp4", enableRangeProcessing: true);
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            error = "Server-side MP4 rendering requires FFmpeg in PATH and at least one video clip in Assets/Clips.",
            ffmpegAvailable = await _ffmpegProbe.IsAvailableAsync(cancellationToken),
            clipAssetsCount = _assetCatalog.GetClipIds().Count
        });
    }

    private MovieItem? ResolveItem(string? region, string? seed, int index)
    {
        var locales = _localeProvider.GetAvailableLocales();
        var resolvedRegion = string.IsNullOrWhiteSpace(region) ? locales[0].Code : region.Trim();
        if (!_localeProvider.Exists(resolvedRegion))
        {
            return null;
        }

        var resolvedSeed = string.IsNullOrEmpty(seed) ? "42" : seed;
        return _movieGenerator.GenerateItem(resolvedRegion, resolvedSeed, likesAvg: 0, reviewsAvg: 0, index: Math.Max(1, index));
    }
}
