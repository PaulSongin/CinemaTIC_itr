using Bogus;
using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services.Generators;

public interface IReviewGenerator
{
    IReadOnlyList<MovieReview> GenerateReviews(
        LocaleDictionary locale,
        DeterministicRng rng,
        Faker faker,
        int count,
        string title,
        string genre,
        string featuredActor,
        string director);
}

public sealed class ReviewGenerator : IReviewGenerator
{
    private static readonly DateOnly AnchorDate = new(2025, 1, 1);

    public IReadOnlyList<MovieReview> GenerateReviews(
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
