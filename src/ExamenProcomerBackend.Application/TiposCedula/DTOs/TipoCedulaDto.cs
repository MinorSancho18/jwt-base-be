namespace ExamenProcomerBackend.Application.TiposCedula.DTOs;

public sealed class TipoCedulaDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CantidadDigitos { get; set; }
}
