CREATE TABLE dbo.Genero (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Codigo NVARCHAR(4) NOT NULL UNIQUE,
    Descripcion NVARCHAR(MAX) NOT NULL
);

INSERT INTO dbo.Genero (Codigo, Descripcion) VALUES ('MASC', 'MASCULINO');
INSERT INTO dbo.Genero (Codigo, Descripcion) VALUES ('FEME', 'FEMENINO');
INSERT INTO dbo.Genero (Codigo, Descripcion) VALUES ('NOAS', 'NO DEFINIDO');
