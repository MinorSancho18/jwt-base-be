namespace ExamenProcomerBackend.Infrastructure.Repositories;

public sealed class ProfesorConGeneroDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int Edad { get; set; }
    public decimal Salario { get; set; }
    public string GeneroDescripcion { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public int GeneroId { get; set; }
}
