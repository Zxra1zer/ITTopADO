public class RequestIdHeaderMiddleware
{
    private readonly RequestDelegate _next;
    public RequestIdHeaderMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = context.Items["RequestId"]?.ToString();
        if (requestId != null)
        {
            context.Response.Headers["X-Request-Id"] = requestId;
        }
        await _next(context);
    }
}