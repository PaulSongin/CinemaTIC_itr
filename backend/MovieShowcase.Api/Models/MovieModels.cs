namespace MovieShowcase.Api.Models;

public sealed record MovieReview(
    int Id,
    string Author,
    double Rating,
    string Text,
    string PublishedDate);

public sealed record MovieItem(
    int Index,
    string Id,
    string Title,
    string MediaType,
    string MediaTypeLabel,
    int? SeasonsCount,
    string? SeasonsLabel,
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
