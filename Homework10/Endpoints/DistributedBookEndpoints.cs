using System.Diagnostics;
using System.Text.Json;
using Homework10.Data;
using Homework10.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace Homework10.Endpoints;

public static class DistributedBookEndpoints
{
    private const string AllBooksKey = "dist:books:all";
    private static string GetBookKey(int id) => $"dist:book:{id}";

    public static void MapDistributedBookEndpoints(this WebApplication app)
    {
        app.MapGet("/distributed/books", async (
            IDistributedCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("DistributedBookCache");
            var stopwatch = Stopwatch.StartNew();

            var cachedJson = await cache.GetStringAsync(AllBooksKey, ct);
            if (cachedJson is not null)
            {
                var cachedBooks = JsonSerializer.Deserialize<List<Book>>(cachedJson) ?? [];
                stopwatch.Stop();
                logger.LogInformation("Redis HIT: {CacheKey} ({ElapsedMs} мс)", AllBooksKey, stopwatch.Elapsed.TotalMilliseconds);

                return Results.Ok(new
                {
                    Source = "Redis (IDistributedCache)",
                    ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                    Count = cachedBooks.Count,
                    Books = cachedBooks
                });
            }

            var books = await db.Books
                .AsNoTracking()
                .OrderBy(b => b.Id)
                .ToListAsync(ct);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };

            await cache.SetStringAsync(AllBooksKey, JsonSerializer.Serialize(books), options, ct);
            stopwatch.Stop();
            logger.LogInformation("Redis MISS: {CacheKey} ({ElapsedMs} мс)", AllBooksKey, stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = "Database",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Count = books.Count,
                Books = books
            });
        });

        app.MapGet("/distributed/books/{id:int}", async (
            int id,
            IDistributedCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("DistributedBookCache");
            var stopwatch = Stopwatch.StartNew();
            var cacheKey = GetBookKey(id);

            var cachedJson = await cache.GetStringAsync(cacheKey, ct);
            if (cachedJson is not null)
            {
                var cachedBook = JsonSerializer.Deserialize<Book>(cachedJson);
                if (cachedBook is not null)
                {
                    stopwatch.Stop();
                    logger.LogInformation("Redis HIT: {CacheKey} ({ElapsedMs} мс)", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

                    return Results.Ok(new
                    {
                        Source = "Redis (IDistributedCache)",
                        ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                        Book = cachedBook
                    });
                }
            }

            var book = await db.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id, ct);

            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };

            await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(book), options, ct);
            stopwatch.Stop();
            logger.LogInformation("Redis MISS: {CacheKey} ({ElapsedMs} мс)", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = "Database",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Book = book
            });
        });

        app.MapDelete("/distributed/books/{id:int}/cache", async (
            int id,
            IDistributedCache cache,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("DistributedBookCache");
            var cacheKey = GetBookKey(id);

            await cache.RemoveAsync(cacheKey, ct);
            await cache.RemoveAsync(AllBooksKey, ct);
            logger.LogInformation("Удалены ключи Redis: {BookKey}, {AllKey}", cacheKey, AllBooksKey);

            return Results.Ok($"Кэш Redis для книги {id} очищен");
        });
    }
}
