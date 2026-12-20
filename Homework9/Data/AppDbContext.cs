using Homework9.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework9.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<WeatherForecast> WeatherForecasts => Set<WeatherForecast>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "CLR via C#", Author = "Джеффри Рихтер", Year = 2012, Price = 2490m },
            new Book { Id = 2, Title = "Чистый код", Author = "Роберт Мартин", Year = 2008, Price = 1890m },
            new Book { Id = 3, Title = "Совершенный код", Author = "Стив Макконнелл", Year = 2004, Price = 2150m },
            new Book { Id = 4, Title = "ASP.NET Core в действии", Author = "Эндрю Лок", Year = 2023, Price = 2790m },
            new Book { Id = 5, Title = "Паттерны проектирования", Author = "Эрих Гамма и др.", Year = 1994, Price = 1990m }
        );

        var seedDate = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<WeatherForecast>().HasData(
            new WeatherForecast { Id = 1, City = "Москва", TemperatureC = -5, Summary = "Снег", UpdatedAt = seedDate },
            new WeatherForecast { Id = 2, City = "Санкт-Петербург", TemperatureC = -2, Summary = "Пасмурно", UpdatedAt = seedDate },
            new WeatherForecast { Id = 3, City = "Новосибирск", TemperatureC = -14, Summary = "Ясно", UpdatedAt = seedDate },
            new WeatherForecast { Id = 4, City = "Казань", TemperatureC = -7, Summary = "Облачно", UpdatedAt = seedDate },
            new WeatherForecast { Id = 5, City = "Сочи", TemperatureC = 11, Summary = "Дождь", UpdatedAt = seedDate }
        );
    }
}
