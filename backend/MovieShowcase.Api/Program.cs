using MovieShowcase.Api.Services;
using MovieShowcase.Api.Services.Export;
using MovieShowcase.Api.Services.Generators;
using MovieShowcase.Api.Services.Trailers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ILocaleProvider, JsonLocaleProvider>();
builder.Services.AddSingleton<ISeedService, SeedService>();
builder.Services.AddSingleton<IFakerFactory, BogusFakerFactory>();
builder.Services.AddSingleton<ITitleGenerator, TitleGenerator>();
builder.Services.AddSingleton<IReviewGenerator, ReviewGenerator>();
builder.Services.AddSingleton<ITrailerAssetCatalog, DiskTrailerAssetCatalog>();
builder.Services.AddSingleton<ITrailerManifestGenerator, TrailerManifestGenerator>();
builder.Services.AddSingleton<IFfmpegProbe, FfmpegProbe>();
builder.Services.AddSingleton<ITrailerCache, TempFolderTrailerCache>();
builder.Services.AddSingleton<ITrailerRenderer, FfmpegTrailerRenderer>();
builder.Services.AddSingleton<ISvgPosterGenerator, SvgPosterGenerator>();
builder.Services.AddSingleton<ITrailerZipExporter, TrailerZipExporter>();
builder.Services.AddSingleton<IMovieGeneratorService, MovieGeneratorService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
