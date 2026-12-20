using Homework11.Data;
using Homework11.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=homework11.db"));

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(BookOutputCacheEndpoints.BooksListPolicy, policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(30))
              .SetVaryByQuery("author", "genre")
              .Tag(BookOutputCacheEndpoints.BooksTag);
    });

    options.AddPolicy(BookOutputCacheEndpoints.BookDetailsPolicy, policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(60))
              .Tag(BookOutputCacheEndpoints.BooksTag);
    });
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseStaticFiles();
app.UseRouting();
app.UseOutputCache();

app.MapGet("/", () => Results.Ok("Homework 11: Output Cache и основы MVC"));
app.MapBookOutputCacheEndpoints();
app.MapControllers();

app.Run();
