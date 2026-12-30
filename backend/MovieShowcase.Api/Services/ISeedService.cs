namespace MovieShowcase.Api.Services;

/// <summary>
/// Full 64-bit deterministic PRNG (SplitMix64) independent of platform Random internals.
/// </summary>
public sealed class DeterministicRng
{
    private ulong _state;

    public DeterministicRng(ulong seed)
    {
        _state = seed;
    }

    public ulong NextUInt64()
    {
        _state += 0x9E3779B97F4A7C15UL;
        ulong z = _state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    public int NextInt32() => (int)(NextUInt64() & 0x7FFFFFFFUL);

    public int NextInt(int maxExclusive)
    {
        if (maxExclusive <= 1) return 0;
        return (int)(NextUInt64() % (ulong)maxExclusive);
    }

    public int NextInt(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive) return minInclusive;
        return minInclusive + NextInt(maxExclusive - minInclusive);
    }

    public double NextDouble()
    {
        // Use top 53 bits for uniform double in [0, 1)
        return (NextUInt64() >> 11) * (1.0 / (1UL << 53));
    }

    public T Pick<T>(IReadOnlyList<T> items)
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Cannot pick from an empty collection.");
        return items[NextInt(items.Count)];
    }
}

public interface ISeedService
{
    ulong DeriveSeed64(string seed, string region, int index, string domain);
    DeterministicRng CreateRng(string seed, string region, int index, string domain);
    int SampleFractionalCount(double average, DeterministicRng rng);
}
