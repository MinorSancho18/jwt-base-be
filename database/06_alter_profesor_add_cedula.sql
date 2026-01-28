-- Agregar columnas Cedula y TipoCedulaId a la tabla Profesor
ALTER TABLE dbo.Profesor
ADD Cedula NVARCHAR(12) NOT NULL DEFAULT '',
    TipoCedulaId INT NOT NULL DEFAULT 1;

-- Agregar constraint para la relación con TipoCedula
ALTER TABLE dbo.Profesor
ADD CONSTRAINT FK_Profesor_TipoCedula
FOREIGN KEY (TipoCedulaId) REFERENCES dbo.TipoCedula(Id);

-- Crear índice para mejor rendimiento de búsquedas por TipoCedulaId
CREATE INDEX IX_Profesor_TipoCedulaId ON dbo.Profesor(TipoCedulaId);
