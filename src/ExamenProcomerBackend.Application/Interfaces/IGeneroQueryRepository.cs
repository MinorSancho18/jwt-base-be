using ExamenProcomerBackend.Domain.Entities;

namespace ExamenProcomerBackend.Application.Interfaces;

public interface IGeneroQueryRepository
{
    Task<Genero?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Genero>> ListarTodosAsync(CancellationToken ct);
}
