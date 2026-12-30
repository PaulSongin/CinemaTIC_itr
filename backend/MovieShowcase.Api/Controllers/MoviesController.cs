using Microsoft.AspNetCore.Mvc;
using MovieShowcase.Api.Services;
using MovieShowcase.Api.Services.Export;

namespace MovieShowcase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MoviesController : ControllerBase
{
    private readonly IMovieGeneratorService _generator;
    private readonly ILocaleProvider _localeProvider;
    private readonly ITrailerZipExporter _zipExporter;

    public MoviesController(
        IMovieGeneratorService generator,
        ILocaleProvider localeProvider,
        ITrailerZipExporter zipExporter)
    {
        _generator = generator;
        _localeProvider = localeProvider;
        _zipExporter = zipExporter;
    }

    [HttpGet]
    public IActionResult GetMovies(
        [FromQuery] string? region,
        [FromQuery] string? seed,
        [FromQuery] double likes = 3.7,
        [FromQuery] double reviews = 2.3,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (ok, error, response) = ResolvePage(region, seed, likes, reviews, page, pageSize);
        if (!ok) return BadRequest(error);
        return Ok(response);
    }

    [HttpGet("export-zip")]
    public async Task<IActionResult> ExportZip(
        [FromQuery] string? region,
        [FromQuery] string? seed,
        [FromQuery] double likes = 3.7,
        [FromQuery] double reviews = 2.3,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var (ok, error, response) = ResolvePage(region, seed, likes, reviews, page, pageSize);
        if (!ok || response is null) return BadRequest(error);

        var result = await _zipExporter.ExportPageAsync(response.Items, cancellationToken);
        if (!result.Ready || result.ZipBytes is null)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = result.ErrorMessage });
        }

        var fileName = $"trailers_{response.Region}_p{response.Page}.zip";
        return File(result.ZipBytes, "application/zip", fileName);
    }

    private (bool Ok, object? Error, Models.MoviesPageResponse? Response) ResolvePage(
        string? region,
        string? seed,
        double likes,
        double reviews,
        int page,
        int pageSize)
    {
        var availableLocales = _localeProvider.GetAvailableLocales();
        var resolvedRegion = string.IsNullOrWhiteSpace(region)
            ? availableLocales[0].Code
            : region.Trim();

        if (!_localeProvider.Exists(resolvedRegion))
        {
            return (false, new
            {
                error = $"Unsupported region '{resolvedRegion}'.",
                availableRegions = availableLocales.Select(l => l.Code)
            }, null);
        }

        if (page < 1)
        {
            return (false, new { error = "Parameter 'page' must be >= 1." }, null);
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return (false, new { error = "Parameter 'pageSize' must be between 1 and 100." }, null);
        }

        var resolvedSeed = string.IsNullOrEmpty(seed) ? "42" : seed;
        var safeLikes = Math.Clamp(likes, 0.0, 10.0);
        var safeReviews = Math.Clamp(reviews, 0.0, 10.0);

        return (true, null, _generator.GeneratePage(resolvedRegion, resolvedSeed, safeLikes, safeReviews, page, pageSize));
    }
}
