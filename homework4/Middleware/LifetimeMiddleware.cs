using homework4.Services;

namespace homework4.Middleware;
public class LifetimeMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SingletonService _singleton;
    public LifetimeMiddleware(
        RequestDelegate next,
        SingletonService singleton)
    {
        _next = next;
        _singleton = singleton;
    }
    public async Task InvokeAsync(
        HttpContext context,
        ScopedService scoped,
        TransientService transient)
    {
        context.Response.ContentType =
            "text/plain; charset=utf-8";
        await context.Response.WriteAsync(
            $"Singleton ID: {_singleton.Id}\n" +
            $"Scoped ID: {scoped.Id}\n" +
            $"Transient ID: {transient.Id}"
        );
        await _next(context);
    }
}