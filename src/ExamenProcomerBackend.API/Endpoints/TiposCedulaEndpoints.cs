using ExamenProcomerBackend.Application.TiposCedula.Handlers;
using ExamenProcomerBackend.Application.TiposCedula.Queries;

namespace ExamenProcomerBackend.API.Endpoints;

public static class TiposCedulaEndpoints
{
    public static RouteGroupBuilder MapTiposCedulaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tipos-cedula")
            .WithTags("TiposCedula")
            .RequireAuthorization();

        group.MapGet("/", async (TipoCedulaQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ListarTodosAsync(ct);
            return r.Success ? Results.Ok(r.Data) : Results.BadRequest(new { error = r.Error });
        }).WithName("ObtenerTiposCedula");

        group.MapGet("/{id:int}", async (int id, TipoCedulaQueryHandler handler, CancellationToken ct) =>
        {
            var r = await handler.ObtenerPorIdAsync(new ObtenerTipoCedulaPorIdQuery(id), ct);
            return r.Success ? Results.Ok(r.Data) : Results.NotFound(new { error = r.Error });
        }).WithName("ObtenerTipoCedulaPorId");

        return group;
    }
}
