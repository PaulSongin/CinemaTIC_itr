using System.IO.Compression;
using MovieShowcase.Api.Models;
using MovieShowcase.Api.Services.Trailers;

namespace MovieShowcase.Api.Services.Export;

public sealed record ZipExportResult(bool Ready, byte[]? ZipBytes, string? ErrorMessage);

public interface ITrailerZipExporter
{
    Task<ZipExportResult> ExportPageAsync(IReadOnlyList<MovieItem> items, CancellationToken cancellationToken = default);
}

public sealed class TrailerZipExporter : ITrailerZipExporter
{
    private readonly IFfmpegProbe _ffmpegProbe;
    private readonly ITrailerAssetCatalog _assetCatalog;
    private readonly ITrailerRenderer _trailerRenderer;

    public TrailerZipExporter(
        IFfmpegProbe ffmpegProbe,
        ITrailerAssetCatalog assetCatalog,
        ITrailerRenderer trailerRenderer)
    {
        _ffmpegProbe = ffmpegProbe;
        _assetCatalog = assetCatalog;
        _trailerRenderer = trailerRenderer;
    }

    public async Task<ZipExportResult> ExportPageAsync(IReadOnlyList<MovieItem> items, CancellationToken cancellationToken = default)
    {
        if (!await _ffmpegProbe.IsAvailableAsync(cancellationToken) || _assetCatalog.GetClipIds().Count == 0)
        {
            return new ZipExportResult(
                Ready: false,
                ZipBytes: null,
                ErrorMessage: "ZIP export of MP4 trailers requires FFmpeg in PATH and video clips in Assets/Clips.");
        }

        using var memory = new MemoryStream();
        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in items)
            {
                var mp4Path = await _trailerRenderer.RenderVideoAsync(item.TrailerManifest, cancellationToken);
                if (mp4Path is null || !File.Exists(mp4Path))
                {
                    continue;
                }

                var entryName = SafeFileName.FromTitle(item.Title, $"movie_{item.Index}", usedNames);
                var entry = archive.CreateEntry(entryName, CompressionLevel.Fastest);

                await using var entryStream = entry.Open();
                await using var fileStream = File.OpenRead(mp4Path);
                await fileStream.CopyToAsync(entryStream, cancellationToken);
            }
        }

        return new ZipExportResult(Ready: true, ZipBytes: memory.ToArray(), ErrorMessage: null);
    }
}
