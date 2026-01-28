-- Script para agregar columna GeneroId a la tabla Profesor existente
-- Valor por defecto: 3 (NO DEFINIDO)

ALTER TABLE Profesor
ADD GeneroId INT NOT NULL DEFAULT 3;

ALTER TABLE Profesor
ADD CONSTRAINT FK_Profesor_Genero
FOREIGN KEY (GeneroId) REFERENCES Genero(Id);
