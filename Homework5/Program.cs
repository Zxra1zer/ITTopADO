
using Homework5.Configuration;
using Homework5.Models;
using Homework5.Options;
using Homework5.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddYamlFile(
    Path.Combine(builder.Environment.ContentRootPath, "appsettings.yml"),
    required: true);
builder.Services.Configure<ApplicationOptions>(
    builder.Configuration.GetSection("Application"));
builder.Services.AddOptions<ApplicationOptions>()
    .Validate(options => !string.IsNullOrWhiteSpace(options.Name),
        "Application Name cannot be empty")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Version),
        "Application Version cannot be empty")
    .Validate(options => options.MaxItems > 0,
        "MaxItems must be greater than zero")
    .ValidateOnStart();
builder.Services.AddSingleton<ApplicationInfoService>();
builder.Services.AddOpenApi();
var app = builder.Build();
app.MapGet("/api/settings", (IConfiguration configuration) =>
{
    var name = configuration["Application:Name"];
    var version = configuration["Application:Version"];
    var maxItems = configuration.GetValue<int>("Application:MaxItems");
    var settings = configuration
        .GetSection("Application")
        .Get<ApplicationSettings>();
    var enableLogging = configuration.GetValue<bool>("Features:EnableLogging");
    var enableCaching = configuration.GetValue<bool>("Features:EnableCaching");
    var enableNotifications = configuration.GetValue<bool>("Features:EnableNotifications");

    return Results.Ok(new
    {
        ByKeys = new
        {
            Name = name,
            Version = version,
            MaxItems = maxItems
        },
        BySection = settings,
        Features = new
        {
            EnableLogging = enableLogging,
            EnableCaching = enableCaching,
            EnableNotifications = enableNotifications
        }
    });
});

app.MapGet("/api/application-info", (ApplicationInfoService service) =>
{
    return Results.Ok(service.GetApplicationInfo());
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");
app.Run();
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
