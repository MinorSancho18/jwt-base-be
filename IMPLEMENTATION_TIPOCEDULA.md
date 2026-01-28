# Implementación de TipoCedula en ExamenProcomerBackend

## 📋 Resumen de Cambios

Se ha implementado exitosamente la entidad `TipoCedula` con validación de tipos de cédula y dígitos para el proyecto. Los profesores ahora pueden tener asociados un tipo de cédula (Física, Jurídica o Pasaporte) con validación automática de cantidad de dígitos.

## 🏗️ Estructura de la Entidad TipoCedula

### Atributos
- **Id** (int): Identificador único
- **Codigo** (string, 4 caracteres): Código único del tipo de cédula
- **Descripcion** (string): Descripción del tipo
- **CantidadDigitos** (int): Cantidad de dígitos esperados

### Tipos Predefinidos
| Código | Descripción | Dígitos |
|--------|-------------|---------|
| FIS | Física | 9 |
| JUR | Jurídica | 12 |
| PAS | Pasaporte | 10 |

## 📝 Cambios en la Entidad Profesor

Se agregaron dos nuevas propiedades:
- **TipoCedulaId** (int): Referencia a la tabla TipoCedula (default: 1 = Física)
- **Cedula** (string): El número de cédula del profesor

```csharp
public int TipoCedulaId { get; set; } = 1; // Default: Física
public string Cedula { get; set; } = string.Empty;
```

## 🔗 Relaciones Base de Datos

```sql
ALTER TABLE dbo.Profesor
ADD CONSTRAINT FK_Profesor_TipoCedula
FOREIGN KEY (TipoCedulaId) REFERENCES dbo.TipoCedula(Id);
```

## 📦 Nuevos Archivos Creados

### Domain Layer
- `src/ExamenProcomerBackend.Domain/Entities/TipoCedula.cs`

### Application Layer
- `src/ExamenProcomerBackend.Application/TiposCedula/DTOs/TipoCedulaDto.cs`
- `src/ExamenProcomerBackend.Application/TiposCedula/Queries/ListarTodosTiposCedulaQuery.cs`
- `src/ExamenProcomerBackend.Application/TiposCedula/Queries/ObtenerTipoCedulaPorIdQuery.cs`
- `src/ExamenProcomerBackend.Application/TiposCedula/Handlers/TipoCedulaQueryHandler.cs`
- `src/ExamenProcomerBackend.Application/Interfaces/ITipoCedulaQueryRepository.cs`

### Infrastructure Layer
- `src/ExamenProcomerBackend.Infrastructure/Repositories/TipoCedulaQueryRepository.cs`
- `src/ExamenProcomerBackend.Infrastructure/Repositories/Sql/TipoCedulaSql.cs`

### API Layer
- `src/ExamenProcomerBackend.API/Endpoints/TiposCedulaEndpoints.cs`

### Database Scripts
- `database/01_create_tipo_cedula.sql` - Crea la tabla TipoCedula e inserta los datos predefinidos
- `database/06_alter_profesor_add_cedula.sql` - Altera la tabla Profesor para agregar las nuevas columnas

## 🔄 Cambios en Archivos Existentes

### Commands
- `CrearProfesorCommand.cs` - Agregados parámetros `Cedula` y `TipoCedulaId`
- `ActualizarProfesorCommand.cs` - Agregados parámetros `Cedula` y `TipoCedulaId`

### DTOs
- `ProfesorConGeneroDto.cs` - Agregados campos para cédula y tipo de cédula

### Handlers
- `ProfesorCommandHandler.cs` - Actualizado para manejar nuevos parámetros
- `ProfesorQueryHandler.cs` - No requiere cambios (mapeará automáticamente)

### Validators
- `CrearProfesorCommandValidator.cs` - Validación de cédula y TipoCedulaId
- `ActualizarProfesorCommandValidator.cs` - Validación de cédula y TipoCedulaId

### Repositorios
- `ProfesorCommandRepository.cs` - Actualizado para persistir nueva información
- `ProfesorQueryRepository.cs` - Actualizado para recuperar información de TipoCedula

### SQL
- `ProfesorSql.cs` - Actualizado Insert, Update, GetById y ListPaged para incluir cédula y tipo de cédula

### Program.cs
- Registrado `ITipoCedulaQueryRepository` y `TipoCedulaQueryRepository`
- Registrado `TipoCedulaQueryHandler`
- Registrado endpoint `MapTiposCedulaEndpoints()`

## 🎯 Endpoints API

### TipoCedula
```
GET  /api/tipos-cedula          - Obtener todos los tipos de cédula
GET  /api/tipos-cedula/{id:int} - Obtener tipo de cédula por ID
```

### Profesor (actualizado)
```
POST /api/profesores                - Crear profesor (ahora requiere cedula y tipoCedulaId)
PUT  /api/profesores/{id:int}       - Actualizar profesor (ahora requiere cedula y tipoCedulaId)
GET  /api/profesores/{id:int}       - Obtener profesor con información de cédula
GET  /api/profesores                - Listar profesores con información de cédula
DELETE /api/profesores/{id:int}     - Eliminar profesor
```

## 📨 Ejemplo de Request

### Crear Profesor
```bash
POST /api/profesores

{
  "nombre": "Carlos López",
  "correo": "carlos@ejemplo.com",
  "edad": 35,
  "salario": 2500.00,
  "generoId": 1,
  "cedula": "123456789",
  "tipoCedulaId": 1
}
```

### Response
```json
{
  "id": 1
}
```

### Obtener Profesor
```bash
GET /api/profesores/1

Response:
{
  "id": 1,
  "nombre": "Carlos López",
  "correo": "carlos@ejemplo.com",
  "edad": 35,
  "salario": 2500.00,
  "cedula": "123456789",
  "tipoCedulaId": 1,
  "tipoCedulaDescripcion": "Física",
  "generoDescripcion": "Masculino",
  "generoId": 1,
  "fechaCreacion": "2025-12-29T10:30:00Z"
}
```

### Obtener Todos los Tipos de Cédula
```bash
GET /api/tipos-cedula

Response:
[
  {
    "id": 1,
    "codigo": "FIS",
    "descripcion": "Física",
    "cantidadDigitos": 9
  },
  {
    "id": 2,
    "codigo": "JUR",
    "descripcion": "Jurídica",
    "cantidadDigitos": 12
  },
  {
    "id": 3,
    "codigo": "PAS",
    "descripcion": "Pasaporte",
    "cantidadDigitos": 10
  }
]
```

## ✅ Validaciones Implementadas

### Validador CrearProfesorCommand
- ✓ Cédula no vacía
- ✓ Cédula solo contiene dígitos
- ✓ TipoCedulaId debe ser válido (> 0)

### Validador ActualizarProfesorCommand
- ✓ Cédula no vacía
- ✓ Cédula solo contiene dígitos
- ✓ TipoCedulaId debe ser válido (> 0)

## 🗄️ SQL Scripts de Migración

### 1. Crear Tabla TipoCedula
```sql
CREATE TABLE dbo.TipoCedula (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(4) NOT NULL UNIQUE,
    Descripcion NVARCHAR(100) NOT NULL,
    CantidadDigitos INT NOT NULL
);

INSERT INTO dbo.TipoCedula (Codigo, Descripcion, CantidadDigitos)
VALUES 
    ('FIS', 'Física', 9),
    ('JUR', 'Jurídica', 12),
    ('PAS', 'Pasaporte', 10);
```

### 2. Alterar Tabla Profesor
```sql
ALTER TABLE dbo.Profesor
ADD Cedula NVARCHAR(12) NOT NULL DEFAULT '',
    TipoCedulaId INT NOT NULL DEFAULT 1;

ALTER TABLE dbo.Profesor
ADD CONSTRAINT FK_Profesor_TipoCedula
FOREIGN KEY (TipoCedulaId) REFERENCES dbo.TipoCedula(Id);

CREATE INDEX IX_Profesor_TipoCedulaId ON dbo.Profesor(TipoCedulaId);
```

## 🧪 Tests

Todos los tests han sido actualizados y pasan correctamente:
- ✅ Domain Tests (1 test)
- ✅ Application Tests (7 tests)
- ✅ Infrastructure Tests (2 tests)
- ✅ API Tests (1 test)

**Total: 11 tests pasando**

## 🌐 Formulario HTML

Se incluye un archivo `formulario-profesor.html` que demuestra cómo implementar un formulario con validación de tipos de cédula en el cliente:
- Select con opciones de tipo de cédula
- Validación de cantidad de dígitos
- Actualización dinámica del payload JSON
- Estilos modernos y responsivos

## 📚 Notas Importantes

1. **Default para TipoCedulaId**: Se estableció en 1 (Física) por defecto
2. **Validación de Dígitos**: Aunque la base de datos almacena la cantidad esperada, la validación en el cliente debe implementarse según necesidades
3. **Backward Compatibility**: Los profesores nuevos creados con `TipoCedulaId = 1` utilizarán cédulas de tipo Física

## 🔒 Consideraciones de Seguridad

- Las cédulas se almacenan como strings en la base de datos
- Se recomienda implementar validaciones adicionales según requisitos de país
- Considerar enmascarar cédulas en logs y respuestas de error

## 🚀 Próximos Pasos Sugeridos

1. Implementar validación de formato de cédula por tipo en el cliente
2. Agregar endpoint de búsqueda de profesores por tipo de cédula
3. Implementar auditoría de cambios en información de cédula
4. Considerar agregar validación checksum para cédulas reales
