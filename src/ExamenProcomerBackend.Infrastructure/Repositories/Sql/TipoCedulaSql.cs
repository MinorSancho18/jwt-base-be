namespace ExamenProcomerBackend.Infrastructure.Repositories.Sql;

public static class TipoCedulaSql
{
    public const string ListAll = @"
SELECT Id, Codigo, Descripcion, CantidadDigitos
FROM dbo.TipoCedula
ORDER BY Id;";

    public const string GetById = @"
SELECT Id, Codigo, Descripcion, CantidadDigitos
FROM dbo.TipoCedula
WHERE Id = @Id;";
}
