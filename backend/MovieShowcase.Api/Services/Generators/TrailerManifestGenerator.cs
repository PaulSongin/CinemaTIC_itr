using MovieShowcase.Api.Models;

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

        var clipCount = rng.NextInt(2, 4);
        var clipIds = new List<string>(clipCount);
        for (var c = 0; c < clipCount; c++)
        {
            clipIds.Add($"clip-{rng.NextInt(1, 7):D2}");
        }

        var audioTrackId = $"audio-{rng.NextInt(1, 5):D2}";

        return new TrailerManifest(
            ManifestVersion: "1.0",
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
            Palette: palette);
    }
}
