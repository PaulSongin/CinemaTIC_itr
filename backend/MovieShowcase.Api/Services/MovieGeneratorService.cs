using Bogus;
using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services;

public sealed class MovieGeneratorService : IMovieGeneratorService
{
    private static readonly DateOnly AnchorDate = new(2025, 1, 1);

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

    private readonly ILocaleProvider _localeProvider;
    private readonly ISeedService _seedService;

    public MovieGeneratorService(ILocaleProvider localeProvider, ISeedService seedService)
    {
        _localeProvider = localeProvider;
        _seedService = seedService;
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

        // Domain 1: CORE — completely isolated from likes and reviews.
        var coreSeed64 = _seedService.DeriveSeed64(seed, region, index, "core");
        var coreRng = new DeterministicRng(coreSeed64);
        var coreFaker = CreateFaker(locale.BogusLocale, coreRng.NextInt32());

        var title = BuildTitle(locale, coreRng);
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

        var synopsis = BuildSynopsis(locale, coreRng, genre, director);
        var trailerManifest = BuildTrailerManifest(locale, coreSeed64, coreRng, title, genre, actors[0]);

        // Domain 2: LIKES — completely isolated from core and reviews.
        var likesRng = _seedService.CreateRng(seed, region, index, "likes");
        var likesCount = _seedService.SampleFractionalCount(likesAvg, likesRng);

        // Domain 3: REVIEWS — completely isolated from core and likes.
        var reviewsRng = _seedService.CreateRng(seed, region, index, "reviews");
        var reviewsCount = _seedService.SampleFractionalCount(reviewsAvg, reviewsRng);
        var reviewsFaker = CreateFaker(locale.BogusLocale, reviewsRng.NextInt32());
        var reviews = BuildReviews(locale, reviewsRng, reviewsFaker, reviewsCount, title, genre, actors[0], director);

        var id = $"{region}-{index}-{coreSeed64:x8}";

        return new MovieItem(
            Index: index,
            Id: id,
            Title: title,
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

    private static Faker CreateFaker(string bogusLocale, int seed)
    {
        return new Faker(bogusLocale)
        {
            Random = new Randomizer(seed)
        };
    }

    private static string BuildTitle(LocaleDictionary locale, DeterministicRng rng)
    {
        var template = rng.Pick(locale.TitleTemplates);
        var abs1 = rng.Pick(locale.AbstractNouns);
        var abs2 = rng.Pick(locale.AbstractNouns);
        if (abs2 == abs1 && locale.AbstractNouns.Count > 1)
        {
            abs2 = locale.AbstractNouns[(locale.AbstractNouns.IndexOf(abs1) + 1) % locale.AbstractNouns.Count];
        }

        return template
            .Replace("{adj}", rng.Pick(locale.Adjectives))
            .Replace("{noun}", rng.Pick(locale.Nouns))
            .Replace("{abstract}", abs1)
            .Replace("{abstract2}", abs2)
            .Replace("{place}", rng.Pick(locale.Places))
            .Replace("{role}", rng.Pick(locale.ProfessionsOrRoles))
            .Replace("{number}", rng.NextInt(2, 100).ToString());
    }

    private static string BuildSynopsis(LocaleDictionary locale, DeterministicRng rng, string genre, string director)
    {
        var template = rng.Pick(locale.SynopsisTemplates);
        return template
            .Replace("{adj}", rng.Pick(locale.Adjectives).ToLowerInvariant())
            .Replace("{noun}", rng.Pick(locale.Nouns).ToLowerInvariant())
            .Replace("{abstract}", rng.Pick(locale.AbstractNouns).ToLowerInvariant())
            .Replace("{place}", rng.Pick(locale.Places))
            .Replace("{role}", rng.Pick(locale.ProfessionsOrRoles))
            .Replace("{genre}", genre.ToLowerInvariant())
            .Replace("{director}", director);
    }

    private static TrailerManifest BuildTrailerManifest(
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

    private static List<MovieReview> BuildReviews(
        LocaleDictionary locale,
        DeterministicRng rng,
        Faker faker,
        int count,
        string title,
        string genre,
        string featuredActor,
        string director)
    {
        var reviews = new List<MovieReview>(count);
        for (var i = 0; i < count; i++)
        {
            var rating = Math.Round(2.5 + rng.NextDouble() * 2.5, 1);
            var phrasePool = rating >= 4.2
                ? locale.ReviewPositivePhrases
                : rating >= 3.4
                    ? locale.ReviewNeutralPhrases
                    : locale.ReviewMixedPhrases;

            var phrase = rng.Pick(phrasePool);
            var template = rng.Pick(locale.ReviewTemplates);
            var text = template
                .Replace("{title}", title)
                .Replace("{genre}", genre)
                .Replace("{actor}", featuredActor)
                .Replace("{director}", director)
                .Replace("{phrase}", phrase);

            var daysAgo = rng.NextInt(1, 1460);
            var publishedDate = AnchorDate.AddDays(-daysAgo).ToString("yyyy-MM-dd");

            reviews.Add(new MovieReview(
                Id: i + 1,
                Author: faker.Name.FullName(),
                Rating: rating,
                Text: text,
                PublishedDate: publishedDate));
        }

        return reviews;
    }
}
