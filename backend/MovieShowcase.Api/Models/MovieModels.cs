namespace MovieShowcase.Api.Models;

public sealed record MovieReview(
    int Id,
    string Author,
    double Rating,
    string Text,
    string PublishedDate);

public sealed record TrailerPalette(
    string Primary,
    string Secondary,
    string Accent);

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
    TrailerPalette Palette);

public sealed record MovieItem(
    int Index,
    string Id,
    string Title,
    string Genre,
    int Year,
    string AgeRating,
    int RuntimeMinutes,
    double Score,
    string Director,
    IReadOnlyList<string> Actors,
    string Synopsis,
    int LikesCount,
    int ReviewsCount,
    IReadOnlyList<MovieReview> Reviews,
    TrailerManifest TrailerManifest);

public sealed record MoviesPageResponse(
    string Region,
    string Seed,
    double LikesAvg,
    double ReviewsAvg,
    int Page,
    int PageSize,
    int StartIndex,
    IReadOnlyList<MovieItem> Items);
