using Bogus;

namespace MovieShowcase.Api.Services.Generators;

public interface IFakerFactory
{
    Faker Create(string bogusLocale, int seed);
}

public sealed class BogusFakerFactory : IFakerFactory
{
    public Faker Create(string bogusLocale, int seed)
    {
        return new Faker(bogusLocale)
        {
            Random = new Randomizer(seed)
        };
    }
}
