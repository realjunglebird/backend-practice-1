using backend_practice_1.Endpoints;

namespace backend_practice_1.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapRequestEndpoints();
        app.MapFileEndpoints();
        app.MapJsonEndpoints();
        app.MapFormEndpoints();

        return app;
    }
}
