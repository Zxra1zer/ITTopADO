using homework4.Services;

namespace homework4.Middleware;
public class ReportMiddleware
{
    private readonly RequestDelegate _next;
    public ReportMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(
        HttpContext context,
        IServiceProvider serviceProvider)
    {
        var type = context.Request.Query["type"].ToString();
        IReportService? reportService = type.ToLower() switch
        {
            "sales" => serviceProvider
                .GetRequiredService<SalesReportService>(),
            "system" => serviceProvider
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
    }
}