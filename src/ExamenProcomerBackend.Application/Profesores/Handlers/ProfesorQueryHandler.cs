using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Application.Profesores.Queries;

namespace ExamenProcomerBackend.Application.Profesores.Handlers;

public class ProfesorQueryHandler : IProfesorQuery
{
    private readonly IProfesorQueryRepository _queryRepo;

    public ProfesorQueryHandler(IProfesorQueryRepository queryRepo) => _queryRepo = queryRepo;

    public virtual async Task<OperationResult<ProfesorDto>> ObtenerPorIdAsync(ObtenerProfesorPorIdQuery query, CancellationToken ct)
    {
        if (query.Id <= 0) return OperationResult<ProfesorDto>.Fail("Id inválido.");

        var p = await _queryRepo.ObtenerPorIdConGeneroAsync(query.Id, ct) as dynamic;
        if (p == null) return OperationResult<ProfesorDto>.Fail("No encontrado.");

        var dto = new ProfesorDto(
            p.Id,
            p.Nombre,
            p.Correo,
            p.Edad,
            p.Salario,
            new GeneroInfoDto(p.GeneroId, p.GeneroDescripcion),
            new TipoCedulaInfoDto(p.TipoCedulaId, p.TipoCedulaDescripcion),
            p.Cedula,
            p.FechaCreacion
        );

        return OperationResult<ProfesorDto>.Ok(dto);
    }

    public virtual async Task<OperationResult<IReadOnlyList<ProfesorDto>>> ListarAsync(ListarProfesoresQuery query, CancellationToken ct)
    {
        var page = query.Page <= 0 ? 1 : query.Page;
        var size = query.PageSize is <= 0 or > 10000 ? 10 : query.PageSize;

        var list = await _queryRepo.ListarConGeneroAsync(page, size, ct);
        var dto = list.Select(p =>
        {
            dynamic prof = p;
            return new ProfesorDto(
                prof.Id,
                prof.Nombre,
                prof.Correo,
                prof.Edad,
                prof.Salario,
                new GeneroInfoDto(prof.GeneroId, prof.GeneroDescripcion),
                new TipoCedulaInfoDto(prof.TipoCedulaId, prof.TipoCedulaDescripcion),
                prof.Cedula,
                prof.FechaCreacion
            );
        }).ToList();

        return OperationResult<IReadOnlyList<ProfesorDto>>.Ok(dto);
    }
}
