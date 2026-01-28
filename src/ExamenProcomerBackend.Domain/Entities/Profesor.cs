namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Profesor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int Edad { get; set; }
    public decimal Salario { get; set; }
    public int GeneroId { get; set; }
    public int TipoCedulaId { get; set; } = 1; // Default: Física
    public string Cedula { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
