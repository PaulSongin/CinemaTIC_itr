using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace MovieShowcase.Api.Services;

public sealed class SeedService : ISeedService
{
    public ulong DeriveSeed64(string seed, string region, int index, string domain)
    {
        ArgumentException.ThrowIfNullOrEmpty(domain);
        var normalizedSeed = seed ?? string.Empty;
        var normalizedRegion = region ?? string.Empty;

        // Null-delimited canonical input prevents concatenation collisions across domains.
        var input = $"{normalizedSeed.Length}:{normalizedSeed}\0{normalizedRegion.Length}:{normalizedRegion}\0{index}\0{domain}";
        var inputBytes = Encoding.UTF8.GetBytes(input);
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(inputBytes, hash);
        return BinaryPrimitives.ReadUInt64LittleEndian(hash[..8]);
    }

    public DeterministicRng CreateRng(string seed, string region, int index, string domain)
    {
        return new DeterministicRng(DeriveSeed64(seed, region, index, domain));
    }

    public int SampleFractionalCount(double average, DeterministicRng rng)
    {
        var clamped = Math.Clamp(average, 0.0, 10.0);
        if (clamped <= 0.0) return 0;
        if (clamped >= 10.0) return 10;

        var floor = (int)Math.Floor(clamped);
        var fractional = clamped - floor;
        return floor + (rng.NextDouble() < fractional ? 1 : 0);
    }
}
