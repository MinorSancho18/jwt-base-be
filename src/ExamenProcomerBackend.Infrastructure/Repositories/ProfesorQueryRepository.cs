using Dapper;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Domain.Entities;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories.Sql;


internal sealed class ProfesorGeneroMap
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int Edad { get; set; }
    public decimal Salario { get; set; }
    public int GeneroId { get; set; }
    public string Cedula { get; set; } = string.Empty;
    public int TipoCedulaId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string GeneroDescripcion { get; set; } = string.Empty;
    public string TipoCedulaDescripcion { get; set; } = string.Empty;
}

public sealed class ProfesorQueryRepository : IProfesorQueryRepository
{
    private readonly DapperContext _ctx;

    public ProfesorQueryRepository(DapperContext ctx) => _ctx = ctx;

    public async Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var result = await conn.QuerySingleOrDefaultAsync<ProfesorGeneroMap>(new CommandDefinition(
            commandText: ProfesorSql.GetById,
            parameters: new { Id = id },
            cancellationToken: ct));

        if (result == null) return null;

        return new Profesor
        {
            Id = result.Id,
            Nombre = result.Nombre,
            Correo = result.Correo,
            Edad = result.Edad,
            Salario = result.Salario,
            GeneroId = result.GeneroId,
            Cedula = result.Cedula,
            TipoCedulaId = result.TipoCedulaId,
            FechaCreacion = result.FechaCreacion
        };
    }

    public async Task<IReadOnlyList<Profesor>> ListarAsync(int page, int pageSize, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var offset = (page - 1) * pageSize;

        var result = await conn.QueryAsync<ProfesorGeneroMap>(new CommandDefinition(
            commandText: ProfesorSql.ListPaged,
            parameters: new { Offset = offset, PageSize = pageSize },
            cancellationToken: ct));

        return result.Select(r => new Profesor
        {
            Id = r.Id,
            Nombre = r.Nombre,
            Correo = r.Correo,
            Edad = r.Edad,
            Salario = r.Salario,
            GeneroId = r.GeneroId,
            Cedula = r.Cedula,
            TipoCedulaId = r.TipoCedulaId,
            FechaCreacion = r.FechaCreacion
        }).ToList();
    }

    public async Task<bool> EmailExisteAsync(string correo, int? excluirId, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var exists = await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            commandText: ProfesorSql.EmailExists,
            parameters: new { Correo = correo, ExcluirId = excluirId },
            cancellationToken: ct));

        return exists == 1;
    }

    public async Task<ProfesorConGeneroDto?> ObtenerPorIdConGeneroAsync(int id, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<ProfesorConGeneroDto>(new CommandDefinition(
            commandText: ProfesorSql.GetById,
            parameters: new { Id = id },
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProfesorConGeneroDto>> ListarConGeneroAsync(int page, int pageSize, CancellationToken ct)
    {
        using var conn = _ctx.CreateConnection();
        var offset = (page - 1) * pageSize;

        var result = await conn.QueryAsync<ProfesorConGeneroDto>(new CommandDefinition(
            commandText: ProfesorSql.ListPaged,
            parameters: new { Offset = offset, PageSize = pageSize },
            cancellationToken: ct));

        return result.ToList();
    }

   
}
