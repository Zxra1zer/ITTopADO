public static class ThemeCookieEndpoints
{
    public static void MapThemeCookieEndpoints(this WebApplication app)
    {
        app.MapGet("/theme", (HttpContext context) =>
        {
            var theme = context.Request.Cookies["theme"] ?? "light";

            return Results.Ok($"Текущая тема: {theme}");
        });
        app.MapPost("/theme/{theme}", (string theme, HttpContext context) =>
        {
            if (theme != "light" && theme != "dark")
            {
                return Results.BadRequest("Допустимы только light и dark");
            }
            context.Response.Cookies.Append("theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });

            return Results.Ok($"Тема {theme} сохранена");
        });
        app.MapPost("/theme/delete", (HttpContext context) =>
        {
            context.Response.Cookies.Delete("theme", new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });
            return Results.Ok("Настройки темы удалены");
        });
    }
}