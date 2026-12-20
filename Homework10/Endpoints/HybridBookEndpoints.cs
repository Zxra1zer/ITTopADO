using System.Diagnostics;
using Homework10.Data;
using Homework10.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace Homework10.Endpoints;

public static class HybridBookEndpoints
{
    private const string AllBooksKey = "hybrid:books:all";
    private const string BooksTag = "books";
    private static string GetBookKey(int id) => $"hybrid:book:{id}";
    private static string GetBookTag(int id) => $"book:{id}";

    public static void MapHybridBookEndpoints(this WebApplication app)
    {
        app.MapGet("/books", async (
            HybridCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("HybridBookCache");
            var stopwatch = Stopwatch.StartNew();
            var fromDatabase = false;

            var options = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(1)
            };

            var books = await cache.GetOrCreateAsync(
                AllBooksKey,
                async token =>
                {
                    fromDatabase = true;
                    return await db.Books
                        .AsNoTracking()
                        .OrderBy(b => b.Id)
                        .ToListAsync(token);
                },
                options,
                [BooksTag],
                ct);

            stopwatch.Stop();
            logger.LogInformation(
                "HybridCache {Status}: {CacheKey} ({ElapsedMs} мс)",
                fromDatabase ? "MISS" : "HIT",
                AllBooksKey,
                stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = fromDatabase ? "Database" : "HybridCache (L1/L2)",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Count = books.Count,
                Books = books
            });
        });

        app.MapGet("/books/{id:int}", async (
            int id,
            HybridCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("HybridBookCache");
            var stopwatch = Stopwatch.StartNew();
            var cacheKey = GetBookKey(id);
            var fromDatabase = false;

            var options = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(1)
            };

            var book = await cache.GetOrCreateAsync<Book?>(
                cacheKey,
                async token =>
                {
                    fromDatabase = true;
                    return await db.Books
                        .AsNoTracking()
                        .FirstOrDefaultAsync(b => b.Id == id, token);
                },
                options,
                [BooksTag, GetBookTag(id)],
                ct);

            stopwatch.Stop();

            if (book is null)
            {
                await cache.RemoveAsync(cacheKey, ct);
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            logger.LogInformation(
                "HybridCache {Status}: {CacheKey} ({ElapsedMs} мс)",
                fromDatabase ? "MISS" : "HIT",
                cacheKey,
                stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = fromDatabase ? "Database" : "HybridCache (L1/L2)",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Book = book
            });
        });

        app.MapPost("/books", async (
            BookRequest request,
            HybridCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
            {
                return Results.BadRequest("Название и автор книги обязательны");
            }

            var book = new Book
            {
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Year = request.Year,
                Price = request.Price
            };

            db.Books.Add(book);
            await db.SaveChangesAsync(ct);

            await cache.RemoveAsync(AllBooksKey, ct);
            await cache.RemoveByTagAsync(BooksTag, ct);

            var logger = loggerFactory.CreateLogger("HybridBookCache");
            logger.LogInformation("Добавлена книга {BookId}. Инвалидирован тег {Tag}", book.Id, BooksTag);

            return Results.Created($"/books/{book.Id}", book);
        });

        app.MapPut("/books/{id:int}", async (
            int id,
            BookRequest request,
            HybridCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
            {
                return Results.BadRequest("Название и автор книги обязательны");
            }

            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            book.Title = request.Title.Trim();
            book.Author = request.Author.Trim();
            book.Year = request.Year;
            book.Price = request.Price;

            await db.SaveChangesAsync(ct);

            await cache.RemoveAsync(GetBookKey(id), ct);
            await cache.RemoveByTagAsync(BooksTag, ct);

            var logger = loggerFactory.CreateLogger("HybridBookCache");
            logger.LogInformation("Обновлена книга {BookId}. Инвалидированы ключ {Key} и тег {Tag}", id, GetBookKey(id), BooksTag);

            return Results.Ok(book);
        });

        app.MapDelete("/books/{id:int}", async (
            int id,
            HybridCache cache,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            db.Books.Remove(book);
            await db.SaveChangesAsync(ct);

            await cache.RemoveAsync(GetBookKey(id), ct);
            await cache.RemoveByTagAsync(BooksTag, ct);

            var logger = loggerFactory.CreateLogger("HybridBookCache");
            logger.LogInformation("Удалена книга {BookId}. Инвалидированы ключ {Key} и тег {Tag}", id, GetBookKey(id), BooksTag);

            return Results.Ok($"Книга {id} удалена");
        });
    }
}
