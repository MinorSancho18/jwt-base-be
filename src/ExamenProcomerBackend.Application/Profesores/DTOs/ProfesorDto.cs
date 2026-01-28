namespace ExamenProcomerBackend.Application.Profesores.DTOs;

public sealed record GeneroInfoDto(int Id, string Descripcion);
public sealed record TipoCedulaInfoDto(int Id, string Descripcion);

public sealed record ProfesorDto(
    int Id, 
    string Nombre, 
    string Correo, 
    int Edad, 
    decimal Salario, 
    GeneroInfoDto Genero, 
    TipoCedulaInfoDto TipoCedula,
    string Cedula,
    DateTime FechaCreacion);
