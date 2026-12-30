using System.Text.Json;
using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services;

public sealed class JsonLocaleProvider : ILocaleProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, LocaleDictionary> _locales;
    private readonly IReadOnlyList<LocaleInfo> _localeInfos;

    public JsonLocaleProvider(IWebHostEnvironment env)
        : this(Path.Combine(env.ContentRootPath, "Data", "Locales"))
    {
    }

    public JsonLocaleProvider(string localesDirectory)
    {
        if (!Directory.Exists(localesDirectory))
        {
            throw new DirectoryNotFoundException($"Locales directory not found: {localesDirectory}");
        }

        _locales = new Dictionary<string, LocaleDictionary>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateFiles(localesDirectory, "*.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
        {
            var json = File.ReadAllText(file);
            var dictionary = JsonSerializer.Deserialize<LocaleDictionary>(json, JsonOptions)
                ?? throw new InvalidDataException($"Failed to deserialize locale file: {file}");

            if (string.IsNullOrWhiteSpace(dictionary.Code))
            {
                throw new InvalidDataException($"Locale file missing 'code': {file}");
            }

            ValidateDictionary(dictionary, file);
            _locales[dictionary.Code] = dictionary;
        }

        if (_locales.Count == 0)
        {
            throw new InvalidOperationException($"No locale JSON files found in: {localesDirectory}");
        }

        _localeInfos = _locales.Values
            .OrderBy(l => l.Code, StringComparer.OrdinalIgnoreCase)
            .Select(l => new LocaleInfo(l.Code, l.DisplayName, l.NativeName))
            .ToList();
    }

    public IReadOnlyList<LocaleInfo> GetAvailableLocales() => _localeInfos;

    public bool Exists(string regionCode) =>
        !string.IsNullOrWhiteSpace(regionCode) && _locales.ContainsKey(regionCode);

    public LocaleDictionary GetLocale(string regionCode)
    {
        if (!string.IsNullOrWhiteSpace(regionCode) && _locales.TryGetValue(regionCode, out var locale))
        {
            return locale;
        }

        throw new KeyNotFoundException($"Locale '{regionCode}' is not available. Available locales: {string.Join(", ", _locales.Keys)}");
    }

    private static void ValidateDictionary(LocaleDictionary d, string file)
    {
        if (d.Genres.Count == 0 || d.TitleTemplates.Count == 0 || d.ReviewTemplates.Count == 0 || d.TrailerTaglines.Count == 0)
        {
            throw new InvalidDataException($"Locale file '{file}' must define non-empty genres, titleTemplates, reviewTemplates, and trailerTaglines.");
        }
    }
}
