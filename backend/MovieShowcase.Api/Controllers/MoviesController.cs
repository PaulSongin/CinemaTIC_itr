using Microsoft.AspNetCore.Mvc;
using MovieShowcase.Api.Services;

namespace MovieShowcase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MoviesController : ControllerBase
{
    private readonly IMovieGeneratorService _generator;
    private readonly ILocaleProvider _localeProvider;

    public MoviesController(IMovieGeneratorService generator, ILocaleProvider localeProvider)
    {
        _generator = generator;
        _localeProvider = localeProvider;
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
        var availableLocales = _localeProvider.GetAvailableLocales();
        var resolvedRegion = string.IsNullOrWhiteSpace(region)
            ? availableLocales[0].Code
            : region.Trim();

        if (!_localeProvider.Exists(resolvedRegion))
        {
            return BadRequest(new
            {
                error = $"Unsupported region '{resolvedRegion}'.",
                availableRegions = availableLocales.Select(l => l.Code)
            });
        }

        if (page < 1)
        {
            return BadRequest(new { error = "Parameter 'page' must be >= 1." });
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new { error = "Parameter 'pageSize' must be between 1 and 100." });
        }

        var resolvedSeed = string.IsNullOrEmpty(seed) ? "42" : seed;
        var safeLikes = Math.Clamp(likes, 0.0, 10.0);
        var safeReviews = Math.Clamp(reviews, 0.0, 10.0);

        var response = _generator.GeneratePage(resolvedRegion, resolvedSeed, safeLikes, safeReviews, page, pageSize);
        return Ok(response);
    }
}
