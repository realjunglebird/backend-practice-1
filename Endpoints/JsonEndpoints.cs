using backend_practice_1.Models;

namespace backend_practice_1.Endpoints;

public static class JsonEndpoints
{
    public static void MapJsonEndpoints(this WebApplication app)
    {
        app.MapGet("/api/user", () =>
        {
            var user = new UserModel()
            {
                Id = 1,
                Name = "John Doe",
                Email = "test@mail.com"
            };
            return Results.Json(user);
        }).WithName("GetUser").WithDescription("Возвращает тестового пользователя");

        app.MapPost("/api/login", (LoginModel model) =>
        {
            return Results.Json(new
            {
                Message = $"Пользователь {model.Username} отправил JSON запрос",
                Time = DateTime.Now,
            });
        }).WithName("LoginUser").WithDescription("Получает JSON с логином и паролем");
    }
}
