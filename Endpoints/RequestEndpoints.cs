namespace backend_practice_1.Endpoints;

public static class RequestEndpoints
{
    public static void MapRequestEndpoints(this WebApplication app)
    {
        // Информация о запросе
        app.MapGet("/request-info", (HttpContext context) =>
        {
            var request = context.Request;

            context.Response.ContentType = "text/plain; charset=utf-8";

            var message = $"""
                            Метод: {request.Method}
                            Путь: {request.Path}
                            QueryString: {request.QueryString}
                            Host: {request.Host}
                            Scheme: {request.Scheme}
                            """;

            return Results.Text(message, "text/plain; charset=utf-8");
        }).WithName("GetRequestInfo").WithDescription("Возвращает информацию о текущем HTTP запросе");

        // Приветствие пользователя
        app.MapGet("/hello", (string? name) =>  // GET /hello?name=Alex
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Гость";
            }

            return Results.Text($"Привет, {name}", "text/plain; charset=utf-8");
        }).WithName("HelloEndpoint").WithDescription("Приветственный endpoint с query параметром name");
    }
}
