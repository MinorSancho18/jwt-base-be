namespace ExamenProcomerBackend.Domain.Entities;

public sealed class TipoCedula
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CantidadDigitos { get; set; }
}
