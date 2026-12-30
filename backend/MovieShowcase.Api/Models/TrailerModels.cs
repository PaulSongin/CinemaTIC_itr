namespace MovieShowcase.Api.Models;

public sealed record TrailerPalette(
    string Primary,
    string Secondary,
    string Accent);

public sealed record TrailerTitleCard(
    string Role,
    string Text,
    double StartSeconds,
    double EndSeconds);

public sealed record TrailerManifest(
    string ManifestVersion,
    string SeedKey,
    int DurationSeconds,
    string Tagline,
    string FeaturedActor,
    string Title,
    string ColorGradePreset,
    double ZoomStart,
    double ZoomEnd,
    double SpeedFactor,
    string TransitionType,
    string AudioTrackId,
    IReadOnlyList<string> ClipIds,
    IReadOnlyList<TrailerTitleCard> TitleCards,
    TrailerPalette Palette);

public sealed record TrailerStatusResponse(
    bool FfmpegAvailable,
    int ClipAssetsCount,
    int AudioAssetsCount,
    bool VideoRenderingReady,
    IReadOnlyList<string> ClipIds,
    IReadOnlyList<string> AudioTrackIds);
