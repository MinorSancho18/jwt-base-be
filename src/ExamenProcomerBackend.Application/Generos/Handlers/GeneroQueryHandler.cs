using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Generos.DTOs;
using ExamenProcomerBackend.Application.Interfaces;

namespace ExamenProcomerBackend.Application.Generos.Handlers;

public sealed class GeneroQueryHandler
{
    private readonly IGeneroQueryRepository _queryRepo;

    public GeneroQueryHandler(IGeneroQueryRepository queryRepo) => _queryRepo = queryRepo;

    public async Task<OperationResult<GeneroDto>> ObtenerPorIdAsync(int id, CancellationToken ct)
    {
        if (id <= 0) return OperationResult<GeneroDto>.Fail("Id inválido.");

        var g = await _queryRepo.ObtenerPorIdAsync(id, ct);
        if (g is null) return OperationResult<GeneroDto>.Fail("Género no encontrado.");

        return OperationResult<GeneroDto>.Ok(new GeneroDto(g.Id, g.Codigo, g.Descripcion));
    }

    public async Task<OperationResult<IReadOnlyList<GeneroDto>>> ListarTodosAsync(CancellationToken ct)
    {
        var list = await _queryRepo.ListarTodosAsync(ct);
        var dto = list.Select(g => new GeneroDto(g.Id, g.Codigo, g.Descripcion)).ToList();
        return OperationResult<IReadOnlyList<GeneroDto>>.Ok(dto);
    }
}
