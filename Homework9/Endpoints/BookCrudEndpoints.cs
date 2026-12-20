using System.Diagnostics;
using Homework9.Caching;
using Homework9.Data;
using Homework9.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Homework9.Endpoints;

public static class BookCrudEndpoints
{
    private const string AllBooksKey = "books:all";
    private static string GetBookKey(int id) => $"book:{id}";

    public static void MapBookCrudEndpoints(this WebApplication app)
    {
        app.MapGet("/books", async (
            BookCatalogCache catalogCache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BookCrudCache");
            var stopwatch = Stopwatch.StartNew();

            if (catalogCache.Cache.TryGetValue(AllBooksKey, out List<Book>? cachedBooks) && cachedBooks is not null)
            {
                stopwatch.Stop();
                logger.LogInformation("Cache HIT: {CacheKey} ({ElapsedMs} мс)", AllBooksKey, stopwatch.Elapsed.TotalMilliseconds);

                return Results.Ok(new
                {
                    Source = "Cache",
                    ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                    Count = cachedBooks.Count,
                    Books = cachedBooks
                });
            }

            var books = await db.Books
                .AsNoTracking()
                .OrderBy(b => b.Id)
                .ToListAsync();

            var options = new MemoryCacheEntryOptions()
                .SetSize(Math.Max(1, books.Count))
                .SetPriority(CacheItemPriority.Normal)
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .SetSlidingExpiration(TimeSpan.FromMinutes(2));

            catalogCache.Cache.Set(AllBooksKey, books, options);
            stopwatch.Stop();
            logger.LogInformation("Cache MISS: {CacheKey} ({ElapsedMs} мс)", AllBooksKey, stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = "Database",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Count = books.Count,
                Books = books
            });
        });

        app.MapGet("/books/{id:int}", async (
            int id,
            BookCatalogCache catalogCache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BookCrudCache");
            var stopwatch = Stopwatch.StartNew();
            var cacheKey = GetBookKey(id);

            if (catalogCache.Cache.TryGetValue(cacheKey, out Book? cachedBook) && cachedBook is not null)
            {
                stopwatch.Stop();
                logger.LogInformation("Cache HIT: {CacheKey} ({ElapsedMs} мс)", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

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

            var options = new MemoryCacheEntryOptions()
                .SetSize(1)
                .SetPriority(CacheItemPriority.High)
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .SetSlidingExpiration(TimeSpan.FromMinutes(2));

            catalogCache.Cache.Set(cacheKey, book, options);
            stopwatch.Stop();
            logger.LogInformation("Cache MISS: {CacheKey} ({ElapsedMs} мс)", cacheKey, stopwatch.Elapsed.TotalMilliseconds);

            return Results.Ok(new
            {
                Source = "Database",
                ElapsedMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
                Book = book
            });
        });

        app.MapDelete("/books/{id:int}/cache", (
            int id,
            BookCatalogCache catalogCache,
            IMemoryCache basicCache,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("BookCrudCache");
            var cacheKey = GetBookKey(id);

            catalogCache.Cache.Remove(cacheKey);
            basicCache.Remove(BasicBookCacheEndpoints.GetCacheKey(id));
            logger.LogInformation("Кэш для книги {BookId} очищен вручную", id);

            return Results.Ok($"Кэш для книги {id} очищен");
        });

        app.MapPost("/books", async (
            BookRequest request,
            BookCatalogCache catalogCache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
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
            await db.SaveChangesAsync();

            catalogCache.Cache.Remove(AllBooksKey);

            var logger = loggerFactory.CreateLogger("BookCrudCache");
            logger.LogInformation("Добавлена книга {BookId}. Инвалидирован ключ {CacheKey}", book.Id, AllBooksKey);

            return Results.Created($"/books/{book.Id}", book);
        });

        app.MapPut("/books/{id:int}", async (
            int id,
            BookRequest request,
            BookCatalogCache catalogCache,
            IMemoryCache basicCache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author))
            {
                return Results.BadRequest("Название и автор книги обязательны");
            }

            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            book.Title = request.Title.Trim();
            book.Author = request.Author.Trim();
            book.Year = request.Year;
            book.Price = request.Price;

            await db.SaveChangesAsync();

            catalogCache.Cache.Remove(AllBooksKey);
            catalogCache.Cache.Remove(GetBookKey(id));
            basicCache.Remove(BasicBookCacheEndpoints.GetCacheKey(id));

            var logger = loggerFactory.CreateLogger("BookCrudCache");
            logger.LogInformation("Обновлена книга {BookId}. Инвалидированы ключи {AllKey} и {BookKey}", id, AllBooksKey, GetBookKey(id));

            return Results.Ok(book);
        });

        app.MapDelete("/books/{id:int}", async (
            int id,
            BookCatalogCache catalogCache,
            IMemoryCache basicCache,
            AppDbContext db,
            ILoggerFactory loggerFactory) =>
        {
            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            db.Books.Remove(book);
            await db.SaveChangesAsync();

            catalogCache.Cache.Remove(AllBooksKey);
            catalogCache.Cache.Remove(GetBookKey(id));
            basicCache.Remove(BasicBookCacheEndpoints.GetCacheKey(id));

            var logger = loggerFactory.CreateLogger("BookCrudCache");
            logger.LogInformation("Удалена книга {BookId}. Инвалидированы ключи {AllKey} и {BookKey}", id, AllBooksKey, GetBookKey(id));

            return Results.Ok($"Книга {id} удалена");
        });
    }
}
