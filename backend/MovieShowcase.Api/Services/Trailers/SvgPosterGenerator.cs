using System.Net;
using System.Text;
using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services.Trailers;

public interface ISvgPosterGenerator
{
    string GenerateSvg(TrailerManifest manifest, string genre, int year);
}

public sealed class SvgPosterGenerator : ISvgPosterGenerator
{
    public string GenerateSvg(TrailerManifest manifest, string genre, int year)
    {
        var title = WebUtility.HtmlEncode(manifest.Title);
        var tagline = WebUtility.HtmlEncode(manifest.Tagline);
        var actor = WebUtility.HtmlEncode(manifest.FeaturedActor);
        var meta = WebUtility.HtmlEncode($"{genre}  •  {year}  •  {manifest.DurationSeconds}s");
        var grade = WebUtility.HtmlEncode(manifest.ColorGradePreset.ToUpperInvariant());
        var primary = manifest.Palette.Primary;
        var secondary = manifest.Palette.Secondary;
        var accent = manifest.Palette.Accent;

        var sb = new StringBuilder(1024);
        sb.Append($"""
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1280 720" width="1280" height="720">
              <defs>
                <linearGradient id="bg" x1="0%" y1="0%" x2="100%" y2="100%">
                  <stop offset="0%" stop-color="{primary}" />
                  <stop offset="55%" stop-color="{secondary}" />
                  <stop offset="100%" stop-color="#05070c" />
                </linearGradient>
                <radialGradient id="glow" cx="78%" cy="22%" r="55%">
                  <stop offset="0%" stop-color="{accent}" stop-opacity="0.38" />
                  <stop offset="100%" stop-color="{accent}" stop-opacity="0" />
                </radialGradient>
                <linearGradient id="scrim" x1="0%" y1="0%" x2="0%" y2="100%">
                  <stop offset="0%" stop-color="#000000" stop-opacity="0.22" />
                  <stop offset="48%" stop-color="#000000" stop-opacity="0.05" />
                  <stop offset="100%" stop-color="#000000" stop-opacity="0.88" />
                </linearGradient>
              </defs>
              <rect width="1280" height="720" fill="url(#bg)" />
              <rect width="1280" height="720" fill="url(#glow)" />
              <rect width="1280" height="720" fill="url(#scrim)" />
              <rect x="44" y="40" width="1192" height="640" rx="18" fill="none" stroke="rgba(255,255,255,0.12)" stroke-width="2" />
              <rect x="72" y="68" width="180" height="36" rx="18" fill="rgba(0,0,0,0.45)" stroke="rgba(255,255,255,0.22)" />
              <text x="162" y="92" font-family="Inter, Segoe UI, Arial, sans-serif" font-size="16" font-weight="700" fill="#f8fafc" text-anchor="middle" letter-spacing="1.4">{grade}</text>
              <text x="72" y="510" font-family="Inter, Segoe UI, Arial, sans-serif" font-size="22" font-weight="600" fill="{accent}" letter-spacing="0.6">{meta}</text>
              <text x="72" y="582" font-family="Inter, Segoe UI, Arial, sans-serif" font-size="62" font-weight="800" fill="#ffffff">{title}</text>
              <text x="72" y="626" font-family="Inter, Segoe UI, Arial, sans-serif" font-size="24" font-weight="400" fill="rgba(255,255,255,0.82)">{tagline}</text>
              <text x="72" y="660" font-family="Inter, Segoe UI, Arial, sans-serif" font-size="19" font-weight="600" fill="rgba(255,255,255,0.68)">Starring {actor}</text>
            </svg>
            """);

        return sb.ToString();
    }
}
