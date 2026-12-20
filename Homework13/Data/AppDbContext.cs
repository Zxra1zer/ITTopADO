using Homework13.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework13.Data;

public class AppDbContext : DbContext
{
    public const int TitleMaxLength = 200;
    public const int AuthorMaxLength = 100;

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Title).IsRequired().HasMaxLength(TitleMaxLength);
            entity.Property(a => a.Content).IsRequired();
            entity.Property(a => a.Author).IsRequired().HasMaxLength(AuthorMaxLength);
            entity.Property(a => a.CreatedAt).IsRequired();

            entity.HasData(
                new Article
                {
                    Id = 1,
                    Title = "Введение в ASP.NET Core",
                    Content = "ASP.NET Core — современная кроссплатформенная платформа для создания веб-приложений и REST API.",
                    Author = "Иван Петров",
                    CreatedAt = seedDate
                },
                new Article
                {
                    Id = 2,
                    Title = "Работа с Entity Framework Core",
                    Content = "EF Core позволяет удобно работать с реляционными базами данных через DbContext и LINQ.",
                    Author = "Анна Смирнова",
                    CreatedAt = seedDate.AddHours(1)
                },
                new Article
                {
                    Id = 3,
                    Title = "Разделение приложения на слои",
                    Content = "Выделение репозиториев, DTO, мапперов и сервисов упрощает тестирование и поддержку кода.",
                    Author = "Дмитрий Соколов",
                    CreatedAt = seedDate.AddHours(2)
                }
            );
        });
    }
}
