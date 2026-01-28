using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class GeneroQueryRepository : IGeneroQueryRepository
{
    private readonly DapperContext _ctx;

    public GeneroQueryRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<Genero?> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Genero>(new CommandDefinition(
            commandText: "SELECT Id, Codigo, Descripcion FROM dbo.Genero WHERE Id = @Id;",
            parameters: new { Id = id },
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Genero>> ListarTodosAsync(CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var result = await conn.QueryAsync<Genero>(new CommandDefinition(
            commandText: "SELECT Id, Codigo, Descripcion FROM dbo.Genero ORDER BY Id;",
            cancellationToken: ct));

        return result.ToList();
    }
}
