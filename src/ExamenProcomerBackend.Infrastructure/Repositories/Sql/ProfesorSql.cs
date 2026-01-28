namespace ExamenProcomerBackend.Infrastructure.Repositories.Sql;

public static class ProfesorSql
{
    public const string Insert = @"
INSERT INTO dbo.Profesor (Nombre, Correo, Edad, Salario, GeneroId, Cedula, TipoCedulaId, FechaCreacion)
VALUES (@Nombre, @Correo, @Edad, @Salario, @GeneroId, @Cedula, @TipoCedulaId, @FechaCreacion);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

    public const string Update = @"
UPDATE dbo.Profesor
SET Nombre = @Nombre,
    Correo = @Correo,
    Edad = @Edad,
    Salario = @Salario,
    GeneroId = @GeneroId,
    Cedula = @Cedula,
    TipoCedulaId = @TipoCedulaId
WHERE Id = @Id;";

    public const string SoftDelete = @"
        DELETE dbo.Profesor
        WHERE Id = @Id;";

    public const string GetById = @"
SELECT p.Id, p.Nombre, p.Correo, p.Edad, p.Salario, p.FechaCreacion, p.Cedula,
       g.Id AS GeneroId, g.Descripcion AS GeneroDescripcion,
       tc.Id AS TipoCedulaId, tc.Descripcion AS TipoCedulaDescripcion
FROM dbo.Profesor p
INNER JOIN dbo.Genero g ON p.GeneroId = g.Id
INNER JOIN dbo.TipoCedula tc ON p.TipoCedulaId = tc.Id
WHERE p.Id = @Id;";

    public const string ListPaged = @"
SELECT p.Id, p.Nombre, p.Correo, p.Edad, p.Salario, p.FechaCreacion, p.Cedula,
       g.Id AS GeneroId, g.Descripcion AS GeneroDescripcion,
       tc.Id AS TipoCedulaId, tc.Descripcion AS TipoCedulaDescripcion
FROM dbo.Profesor p
INNER JOIN dbo.Genero g ON p.GeneroId = g.Id
INNER JOIN dbo.TipoCedula tc ON p.TipoCedulaId = tc.Id
ORDER BY p.Id
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

    public const string EmailExists = @"
SELECT CASE WHEN EXISTS(
    SELECT 1 FROM dbo.Profesor
    WHERE Correo = @Correo AND (@ExcluirId IS NULL OR Id <> @ExcluirId)
) THEN 1 ELSE 0 END;";
}
