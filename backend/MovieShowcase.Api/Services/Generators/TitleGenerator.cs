using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services.Generators;

public interface ITitleGenerator
{
    string GenerateTitle(LocaleDictionary locale, DeterministicRng rng);
    string GenerateSynopsis(LocaleDictionary locale, DeterministicRng rng, string genre, string director);
}

public sealed class TitleGenerator : ITitleGenerator
{
    public string GenerateTitle(LocaleDictionary locale, DeterministicRng rng)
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

    public string GenerateSynopsis(LocaleDictionary locale, DeterministicRng rng, string genre, string director)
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
}
