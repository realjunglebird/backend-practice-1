namespace backend_practice_1.Endpoints;

public static class FormEndpoint
{
    public static void MapFormEndpoints(this WebApplication app)
    {
        app.MapGet("/form", (IWebHostEnvironment env) =>
        {
            var root = env.ContentRootPath;
            
            var filePath = Path.Combine(root, "Pages", "form.html");
            
            return Results.File(filePath, "text/html");
        }).WithName("ShowForm").WithDescription("Отображать HTML форму");

        app.MapPost("/form", async (HttpRequest request) =>
        {
            var form = await request.ReadFormAsync();

            var name = form["name"].ToString();

            if (string.IsNullOrWhiteSpace(name)) name = "Гость";

            var message = $"Привет, {name}! Форма успешно отправлена";

            return Results.Text(message, "text/plain");
        }).WithName("SubmitForm").WithDescription("Получает данные HTML формы и возвращает ответ");
    }
}
