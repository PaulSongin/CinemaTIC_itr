using Microsoft.AspNetCore.Mvc;
using MovieShowcase.Api.Services;

namespace MovieShowcase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class LocalesController : ControllerBase
{
    private readonly ILocaleProvider _localeProvider;

    public LocalesController(ILocaleProvider localeProvider)
    {
        _localeProvider = localeProvider;
    }

    [HttpGet]
    public IActionResult GetLocales()
    {
        return Ok(_localeProvider.GetAvailableLocales());
    }
}
