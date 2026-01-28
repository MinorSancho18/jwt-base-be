-- Crear tabla TipoCedula
CREATE TABLE dbo.TipoCedula (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(4) NOT NULL UNIQUE,
    Descripcion NVARCHAR(100) NOT NULL,
    CantidadDigitos INT NOT NULL
);

-- Insertar datos predeterminados
INSERT INTO dbo.TipoCedula (Codigo, Descripcion, CantidadDigitos)
VALUES 
    ('FIS', 'Física', 9),
    ('JUR', 'Jurídica', 12),
    ('PAS', 'Pasaporte', 10);
