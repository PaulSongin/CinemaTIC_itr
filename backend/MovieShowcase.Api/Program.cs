using MovieShowcase.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ILocaleProvider, JsonLocaleProvider>();
builder.Services.AddSingleton<ISeedService, SeedService>();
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
app.MapControllers();

app.Run();
