using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services;

public interface ILocaleProvider
{
    IReadOnlyList<LocaleInfo> GetAvailableLocales();
    LocaleDictionary GetLocale(string regionCode);
    bool Exists(string regionCode);
}
