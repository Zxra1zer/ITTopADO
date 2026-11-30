using MiddlewareHomework.Middleware;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Задание 1: терминальный обработчик Run
app.Map("/run", branch =>
{
    branch.Run(async context =>
    {
        string url = context.Request.Path;
        string method = context.Request.Method;
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string message = $"""
                          Запрошенный ресурс: {url}
                          HTTP-метод: {method}
                          Время сервера: {time}
                          """;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(message);
    });
});

// Задание 2: обработка запросов с помощью Use
app.Map("/use", branch =>
{
    branch.Use(async (context, next) =>
    {
        Console.WriteLine("Первый middleware: начало обработки");
        await next();
        Console.WriteLine("Первый middleware: после next");
    });

    branch.Use(async (context, next) =>
    {
        Console.WriteLine("Второй middleware: начало обработки");
        context.Response.Headers["X-Processed-By"] = "SecondMiddleware";
        await next();
        Console.WriteLine("Второй middleware: после next");
    });

    branch.Run(async context =>
    {
        Console.WriteLine("Терминальный обработчик");
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("Ответ сформирован!");
    });
});

// Задание 3: собственный middleware
app.Map("/custom", branch =>
{
    branch.UseMiddleware<KeyMiddleware>();
    branch.Run(async context =>
    {
        context.Response.ContentType = "text/plain; charset=utf-8";

        await context.Response.WriteAsync(
            $"Параметр key получен: {context.Request.Query["key"]}"
        );
    });
});

app.Run();