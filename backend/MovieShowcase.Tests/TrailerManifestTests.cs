using MovieShowcase.Api.Services;
using MovieShowcase.Api.Services.Trailers;

namespace MovieShowcase.Tests;

public sealed class TrailerManifestTests
{
    private static string ResolveLocalesDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "MovieShowcase.Api", "Data", "Locales");
            if (Directory.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate MovieShowcase.Api/Data/Locales.");
    }

    [Fact]
    public void TrailerManifest_ContainsOrderedTitleCardsAndValidRanges()
    {
        var locales = new JsonLocaleProvider(ResolveLocalesDir());
        var generator = new MovieGeneratorService(locales, new SeedService());

        var movie = generator.GenerateItem("en-US", "trailer-seed-123", likesAvg: 2, reviewsAvg: 1, index: 5);
        var manifest = movie.TrailerManifest;

        Assert.InRange(manifest.DurationSeconds, 5, 10);
        Assert.InRange(manifest.ClipIds.Count, 2, 3);
        Assert.Equal(3, manifest.TitleCards.Count);
        Assert.Equal("tagline", manifest.TitleCards[0].Role);
        Assert.Equal("actor", manifest.TitleCards[1].Role);
        Assert.Equal("title", manifest.TitleCards[2].Role);
        Assert.Equal(movie.Title, manifest.TitleCards[2].Text);
        Assert.True(manifest.ZoomEnd > manifest.ZoomStart);
    }

    [Fact]
    public void SvgPosterGenerator_RendersMovieTitleAndTagline()
    {
        var locales = new JsonLocaleProvider(ResolveLocalesDir());
        var generator = new MovieGeneratorService(locales, new SeedService());
        var svgGen = new SvgPosterGenerator();

        var movie = generator.GenerateItem("de-DE", "poster-seed-77", likesAvg: 0, reviewsAvg: 0, index: 2);
        var svg = svgGen.GenerateSvg(movie.TrailerManifest, movie.Genre, movie.Year);

        Assert.Contains("<svg", svg);
        Assert.Contains(System.Net.WebUtility.HtmlEncode(movie.Title), svg);
        Assert.Contains(System.Net.WebUtility.HtmlEncode(movie.TrailerManifest.FeaturedActor), svg);
    }

    [Fact]
    public void TrailerManifest_SelectsDistinctClips()
    {
        var locales = new JsonLocaleProvider(ResolveLocalesDir());
        var generator = new MovieGeneratorService(locales, new SeedService());

        for (var i = 1; i <= 50; i++)
        {
            var movie = generator.GenerateItem("en-US", $"distinct-seed-{i}", likesAvg: 0, reviewsAvg: 0, index: i);
            var clipIds = movie.TrailerManifest.ClipIds;
            Assert.Equal(clipIds.Count, clipIds.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        }
    }

    [Fact]
    public void DiskTrailerAssetCatalog_LoadsAllBundledAssets()
    {
        var assetsDir = Path.GetFullPath(Path.Combine(ResolveLocalesDir(), "..", "..", "Assets"));
        var catalog = new DiskTrailerAssetCatalog(assetsDir);

        var clipIds = catalog.GetClipIds();
        var audioIds = catalog.GetAudioTrackIds();

        Assert.Equal(12, clipIds.Count);
        Assert.Equal(4, audioIds.Count);
        foreach (var clipId in clipIds)
        {
            Assert.NotNull(catalog.ResolveClipPath(clipId));
            Assert.NotNull(catalog.ResolveThumbnailPath(clipId));
        }
        foreach (var audioId in audioIds)
        {
            Assert.NotNull(catalog.ResolveAudioPath(audioId));
        }
    }
}
