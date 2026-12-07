using System.Text.Json;

public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this WebApplication app)
    {
        app.MapPost("/cart/add/{id:int}", (int id, HttpContext context) =>
        {
            var basketId = context.Session.GetString("BasketId");
            if (basketId == null)
            {
                basketId = Guid.NewGuid().ToString();
                context.Session.SetString("BasketId", basketId);
            }
            var productsJson = context.Session.GetString("Products");
            var products = productsJson == null
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(productsJson)!;
            products.Add(id);
            context.Session.SetString(
                "Products",
                JsonSerializer.Serialize(products));

            return Results.Ok($"Товар {id} добавлен в корзину. Корзина: {basketId}");
        });

        app.MapGet("/cart", (HttpContext context) =>
        {
            var basketId = context.Session.GetString("BasketId");

            var productsJson = context.Session.GetString("Products");

            var products = productsJson == null
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(productsJson)!;

            return Results.Ok(new
            {
                BasketId = basketId,
                Products = products
            });
        });
        app.MapPost("/cart/clear", (HttpContext context) =>
        {
            context.Session.Remove("BasketId");
            context.Session.Remove("Products");

            return Results.Ok("Корзина очищена");
        });

        app.MapGet("/visits", (HttpContext context) =>
        {
            var visits = context.Session.GetInt32("Visits") ?? 0;

            visits++;

            context.Session.SetInt32("Visits", visits);

            return Results.Ok($"Количество посещений: {visits}");
        });
    }
}