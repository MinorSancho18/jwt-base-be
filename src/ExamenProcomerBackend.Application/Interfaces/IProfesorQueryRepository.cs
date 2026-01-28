

using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IProfesorQueryRepository
{
    Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Profesor>> ListarAsync(int page, int pageSize, CancellationToken ct);
    Task<bool> EmailExisteAsync(string correo, int? excluirId, CancellationToken ct);
    Task<ProfesorConGeneroDto?> ObtenerPorIdConGeneroAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ProfesorConGeneroDto>> ListarConGeneroAsync(int page, int pageSize, CancellationToken ct);
}
