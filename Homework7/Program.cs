var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/", (ILogger<Program> logger, HttpContext context) =>
{
    logger.LogTrace("Trace: обработка запроса {Method} {Path}",
        context.Request.Method, context.Request.Path);

    logger.LogDebug("Debug: начало обработки главной страницы");

    logger.LogInformation("Главная страница успешно открыта");

    return Results.Ok("Главная страница");
});

app.MapGet("/users/{id:int}", (int id, ILogger<Program> logger, HttpContext context) =>
{
    logger.LogInformation(
        "Запрос пользователя. Method: {Method}, Path: {Path}, UserId: {UserId}",
        context.Request.Method, context.Request.Path, id);

    if (id <= 0)
    {
        logger.LogWarning("Некорректный UserId: {UserId}", id);
        return Results.BadRequest("Некорректный идентификатор");
    }

    if (id == 404)
    {
        logger.LogWarning("Пользователь не найден. UserId: {UserId}", id);
        return Results.NotFound("Пользователь не найден");
    }

    logger.LogInformation("Пользователь найден. UserId: {UserId}", id);

    return Results.Ok($"Пользователь {id}");
});

app.MapGet("/error", (ILogger<Program> logger) =>
{
    try
    {
        throw new InvalidOperationException("Тестовая ошибка");
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "Ошибка при выполнении операции");
        logger.LogCritical("Критическая ситуация на маршруте /error");

        return Results.Problem(
            title: "Внутренняя ошибка сервера",
            statusCode: 500);
    }
});

app.MapGet("/middleware-error", (ILogger<Program> logger) =>
{
    logger.LogInformation("Запуск тестового исключения для middleware");

    throw new InvalidOperationException("Тестовая ошибка middleware");
});

app.Run();