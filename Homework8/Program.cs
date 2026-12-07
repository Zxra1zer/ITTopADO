var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
var app = builder.Build();
app.UseSession();
app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<RequestIdHeaderMiddleware>();
app.MapGet("/", (HttpContext context) =>
{
    var requestId = context.Items["RequestId"]?.ToString();

    return Results.Ok($"Главная страница. Request ID: {requestId}");
});
app.MapGet("/about", (HttpContext context) =>
{
    var requestId = context.Items["RequestId"]?.ToString();

    return Results.Ok($"Страница About. Request ID: {requestId}");
});
app.MapGet("/products/{id:int}", (int id, HttpContext context) =>
{
    var requestId = context.Items["RequestId"]?.ToString();

    return Results.Ok($"Товар {id}. Request ID: {requestId}");
});
app.MapThemeCookieEndpoints();
app.MapSessionEndpoints();
app.Run();