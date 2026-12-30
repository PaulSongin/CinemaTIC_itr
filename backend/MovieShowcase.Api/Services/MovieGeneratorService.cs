using MovieShowcase.Api.Models;
using MovieShowcase.Api.Services.Generators;

namespace MovieShowcase.Api.Services;

public sealed class MovieGeneratorService : IMovieGeneratorService
{
    private readonly ILocaleProvider _localeProvider;
    private readonly ISeedService _seedService;
    private readonly IFakerFactory _fakerFactory;
    private readonly ITitleGenerator _titleGenerator;
    private readonly IReviewGenerator _reviewGenerator;
    private readonly ITrailerManifestGenerator _trailerManifestGenerator;

    public MovieGeneratorService(
        ILocaleProvider localeProvider,
        ISeedService seedService,
        IFakerFactory? fakerFactory = null,
        ITitleGenerator? titleGenerator = null,
        IReviewGenerator? reviewGenerator = null,
        ITrailerManifestGenerator? trailerManifestGenerator = null)
    {
        _localeProvider = localeProvider;
        _seedService = seedService;
        _fakerFactory = fakerFactory ?? new BogusFakerFactory();
        _titleGenerator = titleGenerator ?? new TitleGenerator();
        _reviewGenerator = reviewGenerator ?? new ReviewGenerator();
        _trailerManifestGenerator = trailerManifestGenerator ?? new TrailerManifestGenerator();
    }

    public MoviesPageResponse GeneratePage(string region, string seed, double likesAvg, double reviewsAvg, int page, int pageSize)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var startIndex = (safePage - 1) * safePageSize + 1;

        var items = new List<MovieItem>(safePageSize);
        for (var i = 0; i < safePageSize; i++)
        {
            items.Add(GenerateItem(region, seed, likesAvg, reviewsAvg, startIndex + i));
        }

        return new MoviesPageResponse(
            Region: region,
            Seed: seed,
            LikesAvg: Math.Clamp(likesAvg, 0.0, 10.0),
            ReviewsAvg: Math.Clamp(reviewsAvg, 0.0, 10.0),
            Page: safePage,
            PageSize: safePageSize,
            StartIndex: startIndex,
            Items: items);
    }

    public MovieItem GenerateItem(string region, string seed, double likesAvg, double reviewsAvg, int index)
    {
        var locale = _localeProvider.GetLocale(region);

        // Domain 1: CORE — isolated from likes and reviews.
        var coreSeed64 = _seedService.DeriveSeed64(seed, region, index, "core");
        var coreRng = new DeterministicRng(coreSeed64);
        var coreFaker = _fakerFactory.Create(locale.BogusLocale, coreRng.NextInt32());

        var title = _titleGenerator.GenerateTitle(locale, coreRng);
        var genre = coreRng.Pick(locale.Genres);
        var year = coreRng.NextInt(1985, 2027);
        var ageRating = coreRng.Pick(locale.RatingLabels);
        var runtimeMinutes = coreRng.NextInt(78, 169);
        var score = Math.Round(5.2 + coreRng.NextDouble() * 4.3, 1);
        var director = coreFaker.Name.FullName();

        var actorCount = coreRng.NextInt(3, 6);
        var actors = new List<string>(actorCount);
        for (var a = 0; a < actorCount; a++)
        {
            actors.Add(coreFaker.Name.FullName());
        }

        var synopsis = _titleGenerator.GenerateSynopsis(locale, coreRng, genre, director);
        var trailerManifest = _trailerManifestGenerator.Generate(locale, coreSeed64, coreRng, title, genre, actors[0]);

        // Determine movie vs series deterministically inside the core domain.
        var isSeries = coreRng.NextDouble() < 0.3;
        var mediaType = isSeries ? "series" : "movie";
        var mediaTypeLabel = isSeries ? locale.SeriesLabel : locale.MovieLabel;
        int? seasonsCount = isSeries ? coreRng.NextInt(1, 9) : null;
        string? seasonsLabel = seasonsCount.HasValue
            ? $"{seasonsCount.Value} {(seasonsCount.Value == 1 ? locale.SeasonSingular : locale.SeasonPlural)}"
            : null;

        // Domain 2: LIKES — isolated from core and reviews.
        var likesRng = _seedService.CreateRng(seed, region, index, "likes");
        var likesCount = _seedService.SampleFractionalCount(likesAvg, likesRng);

        // Domain 3: REVIEWS — isolated from core and likes.
        var reviewsRng = _seedService.CreateRng(seed, region, index, "reviews");
        var reviewsCount = _seedService.SampleFractionalCount(reviewsAvg, reviewsRng);
        var reviewsFaker = _fakerFactory.Create(locale.BogusLocale, reviewsRng.NextInt32());
        var reviews = _reviewGenerator.GenerateReviews(
            locale,
            reviewsRng,
            reviewsFaker,
            reviewsCount,
            title,
            genre,
            actors[0],
            director);

        var id = $"{region}-{index}-{coreSeed64:x8}";

        return new MovieItem(
            Index: index,
            Id: id,
            Title: title,
            MediaType: mediaType,
            MediaTypeLabel: mediaTypeLabel,
            SeasonsCount: seasonsCount,
            SeasonsLabel: seasonsLabel,
            Genre: genre,
            Year: year,
            AgeRating: ageRating,
            RuntimeMinutes: runtimeMinutes,
            Score: score,
            Director: director,
            Actors: actors,
            Synopsis: synopsis,
            LikesCount: likesCount,
            ReviewsCount: reviewsCount,
            Reviews: reviews,
            TrailerManifest: trailerManifest);
    }
}
