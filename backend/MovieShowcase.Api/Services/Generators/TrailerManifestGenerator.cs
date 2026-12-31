using MovieShowcase.Api.Models;
using MovieShowcase.Api.Services.Trailers;

namespace MovieShowcase.Api.Services.Generators;

public interface ITrailerManifestGenerator
{
    TrailerManifest Generate(
        LocaleDictionary locale,
        ulong coreSeed64,
        DeterministicRng rng,
        string title,
        string genre,
        string featuredActor);
}

public sealed class TrailerManifestGenerator : ITrailerManifestGenerator
{
    private static readonly string[] DefaultClipIds =
    [
        "clip-01", "clip-02", "clip-03", "clip-04", "clip-05", "clip-06",
        "clip-07", "clip-08", "clip-09", "clip-10", "clip-11", "clip-12"
    ];
    private static readonly string[] DefaultAudioIds = ["audio-01", "audio-02", "audio-03", "audio-04"];

    private static readonly string[] ColorGradePresets =
    [
        "noir-cyan",
        "amber-teal",
        "crimson-dusk",
        "emerald-mist",
        "vintage-kodak",
        "arctic-steel"
    ];

    private static readonly string[] TransitionTypes =
    [
        "crossfade",
        "dip-to-black",
        "flash-cut",
        "slide-left",
        "zoom-blur"
    ];

    private static readonly TrailerPalette[] Palettes =
    [
        new("#0f172a", "#1e293b", "#38bdf8"),
        new("#1c1917", "#44403c", "#f59e0b"),
        new("#1e1b2e", "#3b1d36", "#f43f5e"),
        new("#0a1f1c", "#134e4a", "#2dd4bf"),
        new("#1f1612", "#4a2c22", "#fb923c"),
        new("#111827", "#1e3a5f", "#818cf8")
    ];

    private readonly ITrailerAssetCatalog? _assetCatalog;

    public TrailerManifestGenerator(ITrailerAssetCatalog? assetCatalog = null)
    {
        _assetCatalog = assetCatalog;
    }

    public TrailerManifest Generate(
        LocaleDictionary locale,
        ulong coreSeed64,
        DeterministicRng rng,
        string title,
        string genre,
        string featuredActor)
    {
        var taglineTemplate = rng.Pick(locale.TrailerTaglines);
        var tagline = taglineTemplate
            .Replace("{genre}", genre.ToLowerInvariant())
            .Replace("{place}", rng.Pick(locale.Places))
            .Replace("{noun}", rng.Pick(locale.Nouns).ToLowerInvariant())
            .Replace("{abstract}", rng.Pick(locale.AbstractNouns).ToLowerInvariant())
            .Replace("{adj}", rng.Pick(locale.Adjectives).ToLowerInvariant());

        var durationSeconds = rng.NextInt(5, 11);
        var colorGrade = rng.Pick(ColorGradePresets);
        var zoomStart = Math.Round(1.0 + rng.NextDouble() * 0.08, 3);
        var zoomEnd = Math.Round(1.12 + rng.NextDouble() * 0.16, 3);
        var speedFactor = Math.Round(0.85 + rng.NextDouble() * 0.35, 2);
        var transition = rng.Pick(TransitionTypes);
        var palette = rng.Pick(Palettes);

        var availableClips = _assetCatalog?.GetClipIds();
        var clipPool = availableClips is { Count: > 0 } ? availableClips : DefaultClipIds;

        var clipCount = rng.NextInt(2, 4);
        var clipIds = new List<string>(clipCount);
        if (clipPool.Count >= clipCount)
        {
            var remaining = new List<string>(clipPool);
            for (var c = 0; c < clipCount; c++)
            {
                var pickIndex = rng.NextInt(remaining.Count);
                clipIds.Add(remaining[pickIndex]);
                remaining.RemoveAt(pickIndex);
            }
        }
        else
        {
            for (var c = 0; c < clipCount; c++)
            {
                clipIds.Add(rng.Pick(clipPool));
            }
        }

        var availableAudio = _assetCatalog?.GetAudioTrackIds();
        var audioPool = availableAudio is { Count: > 0 } ? availableAudio : DefaultAudioIds;
        var audioTrackId = rng.Pick(audioPool);

        var t1 = Math.Round(durationSeconds * 0.34, 2);
        var t2 = Math.Round(durationSeconds * 0.62, 2);
        var titleCards = new List<TrailerTitleCard>
        {
            new("tagline", tagline, 0.2, t1),
            new("actor", featuredActor, t1, t2),
            new("title", title, t2, durationSeconds)
        };

        return new TrailerManifest(
            ManifestVersion: "1.1",
            SeedKey: $"{coreSeed64:x16}",
            DurationSeconds: durationSeconds,
            Tagline: tagline,
            FeaturedActor: featuredActor,
            Title: title,
            ColorGradePreset: colorGrade,
            ZoomStart: zoomStart,
            ZoomEnd: zoomEnd,
            SpeedFactor: speedFactor,
            TransitionType: transition,
            AudioTrackId: audioTrackId,
            ClipIds: clipIds,
            TitleCards: titleCards,
            Palette: palette);
    }
}
