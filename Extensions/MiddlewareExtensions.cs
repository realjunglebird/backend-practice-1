using backend_practice_1.Middleware;

namespace backend_practice_1.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestLoggingMiddleware>();
    }

    public static IApplicationBuilder UseTerminalMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TerminalMiddleware>();
    }
}
