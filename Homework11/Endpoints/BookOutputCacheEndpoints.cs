using Homework11.Data;
using Homework11.Models;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace Homework11.Endpoints;

public static class BookOutputCacheEndpoints
{
    public const string BooksListPolicy = "BooksListPolicy";
    public const string BookDetailsPolicy = "BookDetailsPolicy";
    public const string BooksTag = "books";

    public static void MapBookOutputCacheEndpoints(this WebApplication app)
    {
        app.MapGet("/books", async (
            string? author,
            string? genre,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("BookOutputCache");
            logger.LogInformation("Обращение к БД: GET /books (author={Author}, genre={Genre})", author, genre);

            var books = await db.Books
                .AsNoTracking()
                .OrderBy(b => b.Id)
                .ToListAsync(ct);

            if (!string.IsNullOrWhiteSpace(author))
            {
                books = books
                    .Where(b => b.Author.Contains(author.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                books = books
                    .Where(b => b.Genre.Contains(genre.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return Results.Ok(new
            {
                GeneratedAt = DateTime.UtcNow,
                Count = books.Count,
                Books = books
            });
        }).CacheOutput(BooksListPolicy);

        app.MapGet("/books/{id:int}", async (
            int id,
            AppDbContext db,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("BookOutputCache");
            logger.LogInformation("Обращение к БД: GET /books/{BookId}", id);

            var book = await db.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id, ct);

            if (book is null)
            {
                return Results.NotFound($"Книга с ID {id} не найдена");
            }

            return Results.Ok(new
            {
                GeneratedAt = DateTime.UtcNow,
                Book = book
            });
        }).CacheOutput(BookDetailsPolicy);

        app.MapPost("/books", async (
            BookRequest request,
            AppDbContext db,
            IOutputCacheStore cacheStore,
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
                Genre = request.Genre.Trim(),
                Year = request.Year,
                Description = request.Description.Trim()
            };

            db.Books.Add(book);
            await db.SaveChangesAsync(ct);

            await cacheStore.EvictByTagAsync(BooksTag, ct);
            loggerFactory.CreateLogger("BookOutputCache")
                .LogInformation("Добавлена книга {BookId}. Output Cache сброшен по тегу {Tag}", book.Id, BooksTag);

            return Results.Created($"/books/{book.Id}", book);
        });

        app.MapPut("/books/{id:int}", async (
            int id,
            BookRequest request,
            AppDbContext db,
            IOutputCacheStore cacheStore,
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
            book.Genre = request.Genre.Trim();
            book.Year = request.Year;
            book.Description = request.Description.Trim();

            await db.SaveChangesAsync(ct);

            await cacheStore.EvictByTagAsync(BooksTag, ct);
            loggerFactory.CreateLogger("BookOutputCache")
                .LogInformation("Обновлена книга {BookId}. Output Cache сброшен по тегу {Tag}", id, BooksTag);

            return Results.Ok(book);
        });

        app.MapDelete("/books/{id:int}", async (
            int id,
            AppDbContext db,
            IOutputCacheStore cacheStore,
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

            await cacheStore.EvictByTagAsync(BooksTag, ct);
            loggerFactory.CreateLogger("BookOutputCache")
                .LogInformation("Удалена книга {BookId}. Output Cache сброшен по тегу {Tag}", id, BooksTag);

            return Results.Ok($"Книга {id} удалена");
        });
    }
}
