using MovieShowcase.Api.Services;

namespace MovieShowcase.Tests;

public sealed class MovieGeneratorTests
{
    private static string ResolveLocalesDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "MovieShowcase.Api", "Data", "Locales");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate MovieShowcase.Api/Data/Locales.");
    }

    private static (ILocaleProvider Locales, ISeedService Seeds, IMovieGeneratorService Generator) CreateServices()
    {
        var locales = new JsonLocaleProvider(ResolveLocalesDir());
        var seeds = new SeedService();
        var generator = new MovieGeneratorService(locales, seeds);
        return (locales, seeds, generator);
    }

    [Fact]
    public void Locales_LoadsAvailableJsonDictionaries()
    {
        var (locales, _, _) = CreateServices();
        var available = locales.GetAvailableLocales();

        Assert.Contains(available, l => l.Code == "en-US");
        Assert.Contains(available, l => l.Code == "de-DE");
    }

    [Theory]
    [InlineData("en-US", "42")]
    [InlineData("en-US", "9876543210123456789")]
    [InlineData("de-DE", "cinema-alpha-2026")]
    public void GeneratePage_IsStrictlyDeterministic(string region, string seed)
    {
        var (_, _, generator) = CreateServices();

        var first = generator.GeneratePage(region, seed, 3.7, 2.3, page: 1, pageSize: 20);
        var second = generator.GeneratePage(region, seed, 3.7, 2.3, page: 1, pageSize: 20);

        Assert.Equal(first.Items.Count, second.Items.Count);
        for (var i = 0; i < first.Items.Count; i++)
        {
            var a = first.Items[i];
            var b = second.Items[i];

            Assert.Equal(a.Index, b.Index);
            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.Title, b.Title);
            Assert.Equal(a.Genre, b.Genre);
            Assert.Equal(a.Year, b.Year);
            Assert.Equal(a.Director, b.Director);
            Assert.Equal(a.Actors, b.Actors);
            Assert.Equal(a.LikesCount, b.LikesCount);
            Assert.Equal(a.ReviewsCount, b.ReviewsCount);
            Assert.Equal(a.Reviews, b.Reviews);
            Assert.Equal(a.TrailerManifest.SeedKey, b.TrailerManifest.SeedKey);
            Assert.Equal(a.TrailerManifest.Tagline, b.TrailerManifest.Tagline);
            Assert.Equal(a.TrailerManifest.ClipIds, b.TrailerManifest.ClipIds);
        }
    }

    [Fact]
    public void ParameterIndependence_ChangingLikesAndReviewsNeverChangesCore()
    {
        var (_, _, generator) = CreateServices();
        const string region = "en-US";
        const string seed = "12345678901234567";

        var baseline = generator.GeneratePage(region, seed, likesAvg: 0.0, reviewsAvg: 0.0, page: 1, pageSize: 25);
        var modified = generator.GeneratePage(region, seed, likesAvg: 9.8, reviewsAvg: 7.4, page: 1, pageSize: 25);

        for (var i = 0; i < baseline.Items.Count; i++)
        {
            var a = baseline.Items[i];
            var b = modified.Items[i];

            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.Title, b.Title);
            Assert.Equal(a.Genre, b.Genre);
            Assert.Equal(a.Year, b.Year);
            Assert.Equal(a.AgeRating, b.AgeRating);
            Assert.Equal(a.RuntimeMinutes, b.RuntimeMinutes);
            Assert.Equal(a.Score, b.Score);
            Assert.Equal(a.Director, b.Director);
            Assert.Equal(a.Actors, b.Actors);
            Assert.Equal(a.Synopsis, b.Synopsis);
            Assert.Equal(a.TrailerManifest.SeedKey, b.TrailerManifest.SeedKey);
            Assert.Equal(a.TrailerManifest.Title, b.TrailerManifest.Title);
            Assert.Equal(a.TrailerManifest.Tagline, b.TrailerManifest.Tagline);
            Assert.Equal(a.TrailerManifest.FeaturedActor, b.TrailerManifest.FeaturedActor);
            Assert.Equal(a.TrailerManifest.DurationSeconds, b.TrailerManifest.DurationSeconds);
            Assert.Equal(a.TrailerManifest.ClipIds, b.TrailerManifest.ClipIds);
            Assert.Equal(a.TrailerManifest.AudioTrackId, b.TrailerManifest.AudioTrackId);
        }

        // Also ensure changing likes never changes reviews!
        var reviewsBaseline = generator.GeneratePage(region, seed, likesAvg: 0.5, reviewsAvg: 4.6, page: 1, pageSize: 25);
        var likesChanged = generator.GeneratePage(region, seed, likesAvg: 8.9, reviewsAvg: 4.6, page: 1, pageSize: 25);

        for (var i = 0; i < reviewsBaseline.Items.Count; i++)
        {
            Assert.Equal(reviewsBaseline.Items[i].ReviewsCount, likesChanged.Items[i].ReviewsCount);
            Assert.Equal(reviewsBaseline.Items[i].Reviews, likesChanged.Items[i].Reviews);
        }
    }

    [Fact]
    public void FractionalAverage_ZeroAlwaysZero_TenAlwaysTen()
    {
        var (_, _, generator) = CreateServices();

        for (var i = 1; i <= 200; i++)
        {
            var zeroItem = generator.GenerateItem("en-US", "boundary-seed", likesAvg: 0.0, reviewsAvg: 0.0, index: i);
            Assert.Equal(0, zeroItem.LikesCount);
            Assert.Equal(0, zeroItem.ReviewsCount);
            Assert.Empty(zeroItem.Reviews);

            var tenItem = generator.GenerateItem("de-DE", "boundary-seed", likesAvg: 10.0, reviewsAvg: 10.0, index: i);
            Assert.Equal(10, tenItem.LikesCount);
            Assert.Equal(10, tenItem.ReviewsCount);
            Assert.Equal(10, tenItem.Reviews.Count);
        }
    }

    [Fact]
    public void FractionalAverage_3_7_ConvergesAcross1000Records()
    {
        var (_, _, generator) = CreateServices();
        const int totalRecords = 1000;
        var likesSum = 0;
        var reviewsSum = 0;

        for (var i = 1; i <= totalRecords; i++)
        {
            var item = generator.GenerateItem("en-US", "stats-seed-99999999", likesAvg: 3.7, reviewsAvg: 3.7, index: i);
            Assert.InRange(item.LikesCount, 3, 4);
            Assert.InRange(item.ReviewsCount, 3, 4);
            Assert.Equal(item.ReviewsCount, item.Reviews.Count);
            likesSum += item.LikesCount;
            reviewsSum += item.ReviewsCount;
        }

        var likesMean = likesSum / (double)totalRecords;
        var reviewsMean = reviewsSum / (double)totalRecords;

        Assert.InRange(likesMean, 3.55, 3.85);
        Assert.InRange(reviewsMean, 3.55, 3.85);
    }

    [Fact]
    public void DifferentRegions_ProduceLocalizedOutput()
    {
        var (_, _, generator) = CreateServices();
        var en = generator.GenerateItem("en-US", "region-seed", 3.0, 2.0, 1);
        var de = generator.GenerateItem("de-DE", "region-seed", 3.0, 2.0, 1);

        Assert.NotEqual(en.Title, de.Title);
        Assert.NotEqual(en.TrailerManifest.Tagline, de.TrailerManifest.Tagline);
    }
}
