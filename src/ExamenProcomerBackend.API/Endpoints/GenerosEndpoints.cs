using ExamenProcomerBackend.Application.Generos.Handlers;

namespace ExamenProcomerBackend.API.Endpoints;

public static class GenerosEndpoints
{
    public static RouteGroupBuilder MapGenerosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/generos")
            .WithTags("Generos")
            .RequireAuthorization();

        group.MapGet("/", async (GeneroQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ListarTodosAsync(ct);
            return r.Success ? Results.Ok(r.Data) : Results.BadRequest(new { error = r.Error });
        }).WithName("ObtenerGeneros");

        group.MapGet("/{id:int}", async (int id, GeneroQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ObtenerPorIdAsync(id, ct);
            return r.Success ? Results.Ok(r.Data) : Results.NotFound(new { error = r.Error });
        }).WithName("ObtenerGeneroPorId");

        return group;
    }
}
