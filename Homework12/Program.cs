using Homework12.Data;
using Homework12.Dtos;
using Homework12.Repositories;
using Homework12.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=homework12.db"));

builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IArticleService, ArticleService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    var service = scope.ServiceProvider.GetRequiredService<IArticleService>();

    var initialArticles = await service.GetAllAsync();
    Console.WriteLine($"Статей в БД: {initialArticles.Count}");

    var created = await service.CreateAsync(new CreateArticleDto
    {
        Title = "Тестовая статья",
        Content = "Проверка создания статьи через ArticleService.",
        Author = "Тестовый автор"
    });
    Console.WriteLine($"Создана статья: #{created.Id} '{created.Title}' ({created.CreatedAt:O})");

    var fetched = await service.GetByIdAsync(created.Id);
    Console.WriteLine($"Найдена по ID: #{fetched?.Id} '{fetched?.Title}'");

    var updated = await service.UpdateAsync(created.Id, new UpdateArticleDto
    {
        Title = "Обновлённая тестовая статья",
        Content = "Обновлённый текст статьи.",
        Author = "Тестовый автор"
    });
    Console.WriteLine($"Обновлена статья: #{updated?.Id} '{updated?.Title}', UpdatedAt={updated?.UpdatedAt:O}");

    var missing = await service.GetByIdAsync(9999);
    Console.WriteLine($"Поиск несуществующей статьи (9999): {(missing is null ? "не найдена" : missing.Title)}");

    try
    {
        await service.CreateAsync(new CreateArticleDto
        {
            Title = "",
            Content = "Текст без заголовка",
            Author = "Автор"
        });
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Валидация сработала: {ex.Message}");
    }

    var deleted = await service.DeleteAsync(created.Id);
    Console.WriteLine($"Удалена статья #{created.Id}: {deleted}");

    var deletedMissing = await service.DeleteAsync(9999);
    Console.WriteLine($"Удаление несуществующей статьи (9999): {deletedMissing}");
}
