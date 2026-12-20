using Homework9.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Homework9.Endpoints;

public static class WeatherEndpoints
{
    public static void MapWeatherEndpoints(this WebApplication app)
    {
        app.MapGet("/weather/{city}", async (
            string city,
            IMemoryCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("WeatherCache");
            var normalizedCity = city.Trim().ToLowerInvariant();
            var cacheKey = $"weather:{normalizedCity}";
            var fromCache = true;

            var forecast = await cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                fromCache = false;
                logger.LogInformation("Cache MISS для прогноза погоды: {CacheKey}", cacheKey);

                var allForecasts = await db.WeatherForecasts
                    .AsNoTracking()
                    .ToListAsync();

                var found = allForecasts.FirstOrDefault(w =>
                    string.Equals(w.City, city.Trim(), StringComparison.OrdinalIgnoreCase));

                if (found is null)
                {
                    return null;
                }

                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60),
                    SlidingExpiration = TimeSpan.FromSeconds(20)
                };

                options.RegisterPostEvictionCallback((key, value, reason, state) =>
                {
                    logger.LogInformation(
                        "Запись кэша {CacheKey} удалена. Причина: {EvictionReason}",
                        key,
                        reason);
                });

                entry.SetOptions(options);
                return found;
            });

            if (forecast is null)
            {
                cache.Remove(cacheKey);
                return Results.NotFound($"Прогноз погоды для города '{city}' не найден");
            }

            if (fromCache)
            {
                logger.LogInformation("Cache HIT для прогноза погоды: {CacheKey}", cacheKey);
            }

            return Results.Ok(new
            {
                Source = fromCache ? "Cache" : "Database",
                AbsoluteExpirationSeconds = 60,
                SlidingExpirationSeconds = 20,
                Forecast = forecast
            });
        });
    }
}
