namespace MovieShowcase.Api.Models;

public sealed class LocaleDictionary
{
    public string Code { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string NativeName { get; init; } = string.Empty;
    public string BogusLocale { get; init; } = "en";
    public List<string> Genres { get; init; } = [];
    public List<string> Adjectives { get; init; } = [];
    public List<string> Nouns { get; init; } = [];
    public List<string> AbstractNouns { get; init; } = [];
    public List<string> Places { get; init; } = [];
    public List<string> ProfessionsOrRoles { get; init; } = [];
    public List<string> TitleTemplates { get; init; } = [];
    public List<string> SynopsisTemplates { get; init; } = [];
    public List<string> ReviewPositivePhrases { get; init; } = [];
    public List<string> ReviewNeutralPhrases { get; init; } = [];
    public List<string> ReviewMixedPhrases { get; init; } = [];
    public List<string> ReviewTemplates { get; init; } = [];
    public List<string> TrailerTaglines { get; init; } = [];
    public List<string> RatingLabels { get; init; } = [];
    public string MovieLabel { get; init; } = "Movie";
    public string SeriesLabel { get; init; } = "Series";
    public string SeasonSingular { get; init; } = "Season";
    public string SeasonPlural { get; init; } = "Seasons";
}

public sealed record LocaleInfo(string Code, string DisplayName, string NativeName);
