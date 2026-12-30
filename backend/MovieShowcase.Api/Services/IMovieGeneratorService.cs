using MovieShowcase.Api.Models;

namespace MovieShowcase.Api.Services;

public interface IMovieGeneratorService
{
    MoviesPageResponse GeneratePage(string region, string seed, double likesAvg, double reviewsAvg, int page, int pageSize);
    MovieItem GenerateItem(string region, string seed, double likesAvg, double reviewsAvg, int index);
}
