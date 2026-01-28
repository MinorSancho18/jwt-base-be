using FluentValidation;
using FluentValidation.Results;
using ExamenProcomerBackend.Application.Interfaces;
using ExamenProcomerBackend.Application.Profesores.DTOs;
using ExamenProcomerBackend.Domain.Entities;
using System.Threading;

namespace ExamenProcomerBackend.Application.Tests;

public class FakeValidator<T> : AbstractValidator<T>
{
    private readonly ValidationResult _result;
    public FakeValidator() => _result = new ValidationResult();
    public FakeValidator(ValidationResult result) => _result = result;
    public override ValidationResult Validate(ValidationContext<T> context) => _result;
    public override Task<ValidationResult> ValidateAsync(ValidationContext<T> context, CancellationToken cancellation = default) => Task.FromResult(_result);
}

// Usuario/Proyecto fakes removed (artifacts deleted)

public class FakeProfesorCommandRepository : ExamenProcomerBackend.Application.Interfaces.IProfesorCommandRepository
{
    public Func<ExamenProcomerBackend.Domain.Entities.Profesor, CancellationToken, Task<int>>? CrearAsyncImpl { get; set; }
    public Func<ExamenProcomerBackend.Domain.Entities.Profesor, CancellationToken, Task<bool>>? ActualizarAsyncImpl { get; set; }
    public Func<int, CancellationToken, Task<bool>>? EliminarLogicoAsyncImpl { get; set; }

    public Task<int> CrearAsync(ExamenProcomerBackend.Domain.Entities.Profesor profesor, CancellationToken ct) => CrearAsyncImpl?.Invoke(profesor, ct) ?? Task.FromResult(0);
    public Task<bool> ActualizarAsync(ExamenProcomerBackend.Domain.Entities.Profesor profesor, CancellationToken ct) => ActualizarAsyncImpl?.Invoke(profesor, ct) ?? Task.FromResult(false);
    public Task<bool> EliminarLogicoAsync(int id, CancellationToken ct) => EliminarLogicoAsyncImpl?.Invoke(id, ct) ?? Task.FromResult(false);
}

public class FakeProfesorQueryRepository : ExamenProcomerBackend.Application.Interfaces.IProfesorQueryRepository
{
    public Func<int, CancellationToken, Task<ExamenProcomerBackend.Domain.Entities.Profesor?>>? ObtenerPorIdAsyncImpl { get; set; }
    public Func<int, int, CancellationToken, Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>>>? ListarAsyncImpl { get; set; }
    public Func<string, int?, CancellationToken, Task<bool>>? EmailExisteAsyncImpl { get; set; }
    public Func<int, CancellationToken, Task<ProfesorConGeneroDto?>>? ObtenerPorIdConGeneroAsyncImpl { get; set; }
    public Func<int, int, CancellationToken, Task<IReadOnlyList<ProfesorConGeneroDto>>>? ListarConGeneroAsyncImpl { get; set; }

    public Task<ExamenProcomerBackend.Domain.Entities.Profesor?> ObtenerPorIdAsync(int id, CancellationToken ct) => ObtenerPorIdAsyncImpl?.Invoke(id, ct) ?? Task.FromResult<ExamenProcomerBackend.Domain.Entities.Profesor?>(null);
    public Task<IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>> ListarAsync(int page, int pageSize, CancellationToken ct) => ListarAsyncImpl?.Invoke(page, pageSize, ct) ?? Task.FromResult((IReadOnlyList<ExamenProcomerBackend.Domain.Entities.Profesor>)Array.Empty<ExamenProcomerBackend.Domain.Entities.Profesor>());
    public Task<bool> EmailExisteAsync(string correo, int? excluirId, CancellationToken ct) => EmailExisteAsyncImpl?.Invoke(correo, excluirId, ct) ?? Task.FromResult(false);
    public Task<ProfesorConGeneroDto?> ObtenerPorIdConGeneroAsync(int id, CancellationToken ct) => ObtenerPorIdConGeneroAsyncImpl?.Invoke(id, ct) ?? Task.FromResult<ProfesorConGeneroDto?>(null);
    public Task<IReadOnlyList<ProfesorConGeneroDto>> ListarConGeneroAsync(int page, int pageSize, CancellationToken ct) => ListarConGeneroAsyncImpl?.Invoke(page, pageSize, ct) ?? Task.FromResult((IReadOnlyList<ProfesorConGeneroDto>)Array.Empty<ProfesorConGeneroDto>());
}
 
