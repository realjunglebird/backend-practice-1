namespace backend_practice_1.Middleware;

public class TerminalMiddleware
{
    private readonly RequestDelegate _next;

    public TerminalMiddleware(RequestDelegate next)
    {
        _next = next; 
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path == "/terminal")
        {
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Терминальный middleware обработал запрос");
        }
        await _next(context);
    }
}
