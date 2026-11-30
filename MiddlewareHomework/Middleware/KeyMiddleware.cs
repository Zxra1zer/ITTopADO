namespace MiddlewareHomework.Middleware;

public class KeyMiddleware
{
    private readonly RequestDelegate _next;
    public KeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        string? key = context.Request.Query["key"];
        if (string.IsNullOrWhiteSpace(key))
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "text/plain; charset=utf-8";

            await context.Response.WriteAsync(
                "Ошибка: параметр key отсутствует или пуст!"
            );

            return;
        }
        await _next(context);
    }
}