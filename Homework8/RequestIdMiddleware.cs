using System.Diagnostics;

public class RequestIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestIdMiddleware> _logger;
    public RequestIdMiddleware(
        RequestDelegate next,
        ILogger<RequestIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString();
        context.Items["RequestId"] = requestId;
        var startTime = DateTimeOffset.UtcNow;
        context.Items["RequestStartedAt"] = startTime;
        var stopwatch = Stopwatch.StartNew();
        _logger.LogInformation(
            "Начало запроса {RequestId} в {StartTime}",
            requestId,
            startTime);
        await _next(context);
        stopwatch.Stop();
        _logger.LogInformation(
            "Запрос {RequestId} завершён. Длительность: {Duration} мс",
            requestId,
            stopwatch.ElapsedMilliseconds);
    }
}