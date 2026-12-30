using System.Text.RegularExpressions;

namespace MovieShowcase.Api.Services.Export;

public static partial class SafeFileName
{
    [GeneratedRegex(@"[^a-zA-Z0-9_\-\p{L}]+", RegexOptions.Compiled)]
    private static partial Regex InvalidCharsRegex();

    public static string FromTitle(string title, string fallback, HashSet<string> usedNames)
    {
        var cleaned = InvalidCharsRegex().Replace(title.Trim(), "_").Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            cleaned = fallback;
        }

        if (cleaned.Length > 80)
        {
            cleaned = cleaned[..80].TrimEnd('_');
        }

        var candidate = cleaned;
        var counter = 2;
        while (!usedNames.Add(candidate))
        {
            candidate = $"{cleaned}_{counter}";
            counter++;
        }

        return $"{candidate}.mp4";
    }
}
