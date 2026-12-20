using Homework11.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework11.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "CLR via C#",
                Author = "Джеффри Рихтер",
                Genre = "Программирование",
                Year = 2012,
                Description = "Подробное руководство по внутреннему устройству .NET и CLR."
            },
            new Book
            {
                Id = 2,
                Title = "Чистый код",
                Author = "Роберт Мартин",
                Genre = "Архитектура",
                Year = 2008,
                Description = "Принципы написания читаемого и поддерживаемого кода."
            },
            new Book
            {
                Id = 3,
                Title = "ASP.NET Core в действии",
                Author = "Эндрю Лок",
                Genre = "Веб-разработка",
                Year = 2023,
                Description = "Практическое руководство по созданию веб-приложений на ASP.NET Core."
            },
            new Book
            {
                Id = 4,
                Title = "Чистая архитектура",
                Author = "Роберт Мартин",
                Genre = "Архитектура",
                Year = 2017,
                Description = "Искусство разработки программного обеспечения и разделения слоёв."
            }
        );
    }
}
