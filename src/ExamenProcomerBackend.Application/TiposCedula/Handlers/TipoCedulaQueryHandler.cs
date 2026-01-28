using ExamenProcomerBackend.Application.Common;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.TiposCedula.DTOs;
using ExamenProcomerBackend.Application.TiposCedula.Queries;

namespace ExamenProcomerBackend.Application.TiposCedula.Handlers;

public sealed class TipoCedulaQueryHandler
{
    private readonly ITipoCedulaQueryRepository _repository;

    public TipoCedulaQueryHandler(ITipoCedulaQueryRepository repository) => _repository = repository;

    public async Task<OperationResult<List<TipoCedulaDto>>> ListarTodosAsync(CancellationToken ct)
    {
        try
        {
            var tiposCedula = await _repository.ListarTodosAsync(ct);
            var dtos = tiposCedula.Select(tc => new TipoCedulaDto
            {
                Id = tc.Id,
                Codigo = tc.Codigo,
                Descripcion = tc.Descripcion,
                CantidadDigitos = tc.CantidadDigitos
            }).ToList();

            return OperationResult<List<TipoCedulaDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            return OperationResult<List<TipoCedulaDto>>.Fail($"Error al listar tipos de cédula: {ex.Message}");
        }
    }

    public async Task<OperationResult<TipoCedulaDto>> ObtenerPorIdAsync(ObtenerTipoCedulaPorIdQuery query, CancellationToken ct)
    {
        try
        {
            var tipoCedula = await _repository.ObtenerPorIdAsync(query.Id, ct);
            if (tipoCedula is null)
                return OperationResult<TipoCedulaDto>.Fail($"Tipo de cédula con id {query.Id} no encontrado");

            var dto = new TipoCedulaDto
            {
                Id = tipoCedula.Id,
                Codigo = tipoCedula.Codigo,
                Descripcion = tipoCedula.Descripcion,
                CantidadDigitos = tipoCedula.CantidadDigitos
            };

            return OperationResult<TipoCedulaDto>.Ok(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<TipoCedulaDto>.Fail($"Error al obtener tipo de cédula: {ex.Message}");
        }
    }
}
