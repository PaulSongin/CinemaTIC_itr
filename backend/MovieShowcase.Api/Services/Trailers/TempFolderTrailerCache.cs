namespace MovieShowcase.Api.Services.Trailers;

public interface ITrailerCache
{
    string GetVideoPath(string seedKey);
    string GetPosterPath(string seedKey);
    bool VideoExists(string seedKey);
    bool PosterExists(string seedKey);
}

public sealed class TempFolderTrailerCache : ITrailerCache
{
    private readonly string _cacheDir;

    public TempFolderTrailerCache(IWebHostEnvironment env)
    {
        _cacheDir = Path.Combine(env.ContentRootPath, "Temp", "Trailers");
        Directory.CreateDirectory(_cacheDir);
    }

    public string GetVideoPath(string seedKey) =>
        Path.Combine(_cacheDir, $"{SanitizeKey(seedKey)}.mp4");

    public string GetPosterPath(string seedKey) =>
        Path.Combine(_cacheDir, $"{SanitizeKey(seedKey)}.jpg");

    public bool VideoExists(string seedKey) => File.Exists(GetVideoPath(seedKey));
    public bool PosterExists(string seedKey) => File.Exists(GetPosterPath(seedKey));

    private static string SanitizeKey(string seedKey)
    {
        var invalid = Path.GetInvalidFileNameChars();
        return new string(seedKey.Where(ch => !invalid.Contains(ch)).ToArray());
    }
}
