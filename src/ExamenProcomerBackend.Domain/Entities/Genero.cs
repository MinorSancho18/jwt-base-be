namespace ExamenProcomerBackend.Domain.Entities;

public sealed class Genero
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}
