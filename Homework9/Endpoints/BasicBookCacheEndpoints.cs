using System.Diagnostics;
using Homework9.Data;
using Homework9.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Homework9.Endpoints;

public static class BasicBookCacheEndpoints
{
    public static string GetCacheKey(int id) => $"basic:book:{id}";

    public static void MapBasicBookCacheEndpoints(this WebApplication app)
    {
        app.MapGet("/basic/books/{id:int}", async (
            int id,
            IMemoryCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BasicBookCache");
            var stopwatch = Stopwatch.StartNew();
            var cacheKey = GetCacheKey(id);

            if (cache.TryGetValue(cacheKey, out Book? cachedBook) && cachedBook is not null)
            {
                stopwatch.Stop();
                logger.LogInformation("Cache HIT для {CacheKey} за {ElapsedMs} мс", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

                return Results.Ok(new
                {
                    Source = "Cache",
                    ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                    Book = cachedBook
                });
            }

            var book = await db.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            cache.Set(cacheKey, book, TimeSpan.FromMinutes(5));
            stopwatch.Stop();
            logger.LogInformation("Cache MISS для {CacheKey} за {ElapsedMs} мс", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = "Database",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Book = book
            });
        });

        app.MapGet("/basic/books/{id:int}/nocache", async (int id, AppDbContext db) =>
        {
            var stopwatch = Stopwatch.StartNew();

            var book = await db.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            stopwatch.Stop();

            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            return Results.Ok(new
            {
                Source = "Database (no cache)",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Book = book
            });
        });

        app.MapDelete("/basic/books/{id:int}/cache", (
            int id,
            IMemoryCache cache,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BasicBookCache");
            var cacheKey = GetCacheKey(id);

            cache.Remove(cacheKey);
            logger.LogInformation("Запись {CacheKey} удалена из кэша", cacheKey);

            return Results.Ok($"Книга {id} удалена из кэша");
        });
    }
}
