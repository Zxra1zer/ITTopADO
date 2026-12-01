using homework4.Services;
using homework4.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<SingletonService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddTransient<TransientService>();
builder.Services.AddTransient<SalesReportService>();
builder.Services.AddTransient<SystemReportService>();
builder.Services.AddScoped<ScopeCheckService>();
var app = builder.Build();

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    branch =>
    {
        branch.Use(async (context, next) =>
        {
            context.Response.Headers["X-Branch"] = "UseWhen";

            await next();
        });
    });
app.MapWhen(
    context => context.Request.Query["debug"] == "true",
    branch =>
    {
        branch.Run(async context =>
        {
            context.Response.ContentType =
                "text/plain; charset=utf-8";

            await context.Response.WriteAsync(
                "Ответ из ветви MapWhen: debug=true"
            );
        });
    });
app.Map("/lifetimes", branch =>
{
    branch.UseMiddleware<LifetimeMiddleware>();
});
app.Map("/scoped", branch =>
{
    branch.Run(async context =>
    {
        var scoped = context.RequestServices
            .GetRequiredService<ScopedService>();
        context.Response.ContentType =
            "text/plain; charset=utf-8";
        await context.Response.WriteAsync(
            $"Scoped ID: {scoped.Id}"
        );
    });
});

app.Map("/report-provider", branch =>
{
    branch.UseMiddleware<ReportMiddleware>();
});
app.Map("/report-context", branch =>
{
    branch.Run(async context =>
    {
        var type = context.Request.Query["type"].ToString();
        IReportService? reportService = type.ToLower() switch
        {
            "sales" => context.RequestServices
                .GetRequiredService<SalesReportService>(),
            "system" => context.RequestServices
                .GetRequiredService<SystemReportService>(),
            _ => null
        };
        context.Response.ContentType =
            "text/plain; charset=utf-8";
        if (reportService == null)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync(
                "Укажите type=sales или type=system"
            );

            return;
        }
        await context.Response.WriteAsync(
            $"Название: {reportService.Name}\n" +
            $"Результат: {reportService.GetReport()}"
        );
    });
});

app.Map("/scope-compare", branch =>
{
    branch.Run(async context =>
    {
        var currentScoped = context.RequestServices
            .GetRequiredService<ScopeCheckService>();
        using var scope = context.RequestServices.CreateScope();
        var newScoped = scope.ServiceProvider
            .GetRequiredService<ScopeCheckService>();
        context.Response.ContentType =
            "text/plain; charset=utf-8";
        await context.Response.WriteAsync(
            $"ID текущего Scope: {currentScoped.Id}\n" +
            $"ID нового Scope: {newScoped.Id}\n" +
            $"ID отличаются: {currentScoped.Id != newScoped.Id}"
        );
    });
});

app.Run(async context =>
{
    context.Response.ContentType =
        "text/plain; charset=utf-8";
    await context.Response.WriteAsync(
        "Ответ из основной ветви"
    );
});
app.Run();