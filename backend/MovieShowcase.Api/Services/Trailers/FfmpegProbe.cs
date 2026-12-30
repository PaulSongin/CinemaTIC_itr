using CliWrap;

namespace MovieShowcase.Api.Services.Trailers;

public interface IFfmpegProbe
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}

public sealed class FfmpegProbe : IFfmpegProbe
{
    private bool? _cached;

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        if (_cached.HasValue) return _cached.Value;

        try
        {
            var result = await Cli.Wrap("ffmpeg")
                .WithArguments(["-version"])
                .WithValidation(CommandResultValidation.None)
                .ExecuteAsync(cancellationToken);

            _cached = result.ExitCode == 0;
        }
        catch
        {
            _cached = false;
        }

        return _cached.Value;
    }
}
