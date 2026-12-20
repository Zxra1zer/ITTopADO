using Homework10.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework10.Data;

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
            new Book { Id = 1, Title = "CLR via C#", Author = "Джеффри Рихтер", Year = 2012, Price = 2490m },
            new Book { Id = 2, Title = "Чистый код", Author = "Роберт Мартин", Year = 2008, Price = 1890m },
            new Book { Id = 3, Title = "Совершенный код", Author = "Стив Макконнелл", Year = 2004, Price = 2150m },
            new Book { Id = 4, Title = "ASP.NET Core в действии", Author = "Эндрю Лок", Year = 2023, Price = 2790m },
            new Book { Id = 5, Title = "Паттерны проектирования", Author = "Эрих Гамма и др.", Year = 1994, Price = 1990m }
        );
    }
}
