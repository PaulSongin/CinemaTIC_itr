using MovieShowcase.Api.Services;
using MovieShowcase.Api.Services.Export;

namespace MovieShowcase.Tests;

public sealed class SeriesAndExportTests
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
    public void SeriesAndMovies_AreGeneratedDeterministicallyWithSeasons()
    {
        var locales = new JsonLocaleProvider(ResolveLocalesDir());
        var generator = new MovieGeneratorService(locales, new SeedService());

        var page = generator.GeneratePage("en-US", "series-seed-42", 3.0, 2.0, page: 1, pageSize: 50);

        Assert.Contains(page.Items, i => i.MediaType == "movie" && i.SeasonsCount is null);
        Assert.Contains(page.Items, i => i.MediaType == "series" && i.SeasonsCount is >= 1 and <= 8 && !string.IsNullOrEmpty(i.SeasonsLabel));

        // Verify likes/reviews changes never flip movie <-> series.
        var pageModified = generator.GeneratePage("en-US", "series-seed-42", 9.9, 8.8, page: 1, pageSize: 50);
        for (var i = 0; i < page.Items.Count; i++)
        {
            Assert.Equal(page.Items[i].MediaType, pageModified.Items[i].MediaType);
            Assert.Equal(page.Items[i].SeasonsCount, pageModified.Items[i].SeasonsCount);
        }
    }

    [Fact]
    public void SafeFileName_SanitizesAndDeduplicates()
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var first = SafeFileName.FromTitle("Echo: Beyond / Seattle?", "movie_1", used);
        var second = SafeFileName.FromTitle("Echo: Beyond / Seattle?", "movie_2", used);

        Assert.Equal("Echo_Beyond_Seattle.mp4", first);
        Assert.Equal("Echo_Beyond_Seattle_2.mp4", second);
    }
}
