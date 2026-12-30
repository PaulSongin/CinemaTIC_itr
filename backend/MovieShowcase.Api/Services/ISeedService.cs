namespace MovieShowcase.Api.Services;

public interface ISeedService
{
    ulong DeriveSeed64(string seed, string region, int index, string domain);
    DeterministicRng CreateRng(string seed, string region, int index, string domain);
    int SampleFractionalCount(double average, DeterministicRng rng);
}
