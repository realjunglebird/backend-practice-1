namespace backend_practice_1.Endpoints;

public static class FileEndpoints
{
    public static void MapFileEndpoints(this WebApplication app)
    {
        app.MapGet("/file", (IWebHostEnvironment env) =>
        {
            var root = env.ContentRootPath;

            var filePath = Path.Combine(root, "Files", "file.txt");
            
            if (!File.Exists(filePath)) return Results.NotFound("Файл не найден");
            
            return Results.File(filePath, "text/plain", "file.txt");
        }).WithName("DownloadFile").WithName("Скачивание текстового файла с сервера");
    }
}