using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;

namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class TipoCedulaQueryRepository : ITipoCedulaQueryRepository
{
    private readonly DapperContext _ctx;

    public TipoCedulaQueryRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<List<TipoCedula>> ListarTodosAsync(CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var tiposCedula = await conn.QueryAsync<TipoCedula>(new CommandDefinition(
            commandText: TipoCedulaSql.ListAll,
            cancellationToken: ct));
        return tiposCedula.ToList();
    }

    public async Task<TipoCedula?> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var tipoCedula = await conn.QueryFirstOrDefaultAsync<TipoCedula>(new CommandDefinition(
            commandText: TipoCedulaSql.GetById,
            parameters: new { Id = id },
            cancellationToken: ct));
        return tipoCedula;
    }
}
