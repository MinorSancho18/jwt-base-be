using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface ITipoCedulaQueryRepository
{
    Task<List<TipoCedula>> ListarTodosAsync(CancellationToken ct);
    Task<TipoCedula?> ObtenerPorIdAsync(int id, CancellationToken ct);
}
