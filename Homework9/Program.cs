using Homework9.Caching;
using Homework9.Data;
using Homework9.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<BookCatalogCache>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=homework9.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => Results.Ok("Homework 9: IMemoryCache в Minimal API"));
app.MapBasicBookCacheEndpoints();
app.MapWeatherEndpoints();
app.MapBookCrudEndpoints();

app.Run();
