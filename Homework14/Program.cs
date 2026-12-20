using Homework14.Caching;
using Homework14.Data;
using Homework14.Repositories;
using Homework14.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=homework14.db"));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379,abortConnect=false,connectTimeout=1000";
    options.InstanceName = "Homework14:";
});

builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1)
    };
});

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(CachePolicies.ArticlesList, policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(30))
              .Tag(CachePolicies.ArticlesOutputTag);
    });

    options.AddPolicy(CachePolicies.ArticleDetails, policy =>
    {
        policy.Expire(TimeSpan.FromSeconds(60))
              .Tag(CachePolicies.ArticlesOutputTag);
    });
});

builder.Services.AddScoped<IArticleRepository, ArticleRepository>();
builder.Services.AddScoped<IArticleService, ArticleService>();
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
app.MapControllers();

app.Run();
