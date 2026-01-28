using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using ExamenProcomerBackend.API.Endpoints;
using ExamenProcomerBackend.Application.Interfaces;
// Removed Usuarios/Proyectos application usings (artifacts deleted)
using ExamenProcomerBackend.Application.Profesores.Handlers;
using ExamenProcomerBackend.Application.Profesores.Commands;
using ExamenProcomerBackend.Application.Profesores.Validators;
using ExamenProcomerBackend.Application.Generos.Handlers;
using ExamenProcomerBackend.Application.TiposCedula.Handlers;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ✅ Minimal API (NO Controllers)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new() { Title = builder.Configuration["Swagger:Title"] ?? "ExamenProcomerBackend API", Version = "v1" });
    
    // Configurar JWT en Swagger
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token JWT.\n\nEjemplo: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configuración JWT
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret no configurado");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer no configurado");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience no configurado");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

builder.Services.AddAuthorization();

var cs = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");

// Infrastructure
builder.Services.AddSingleton(new DapperContext(cs));
builder.Services.AddScoped<IProfesorCommandRepository, ProfesorCommandRepository>();
builder.Services.AddScoped<IProfesorQueryRepository, ProfesorQueryRepository>();
builder.Services.AddScoped<IGeneroQueryRepository, GeneroQueryRepository>();
builder.Services.AddScoped<ITipoCedulaQueryRepository, TipoCedulaQueryRepository>();

// Validators
builder.Services.AddScoped<IValidator<CrearProfesorCommand>, CrearProfesorCommandValidator>();
builder.Services.AddScoped<IValidator<ActualizarProfesorCommand>, ActualizarProfesorCommandValidator>();

// Handlers (concretos)
builder.Services.AddScoped<ProfesorCommandHandler>();
builder.Services.AddScoped<ProfesorQueryHandler>();
builder.Services.AddScoped<GeneroQueryHandler>();
builder.Services.AddScoped<TipoCedulaQueryHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ⚠️ IMPORTANTE: UseAuthentication ANTES de UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { status = "ok", solution = "ExamenProcomerBackend", utc = DateTime.UtcNow }));

// Mapear endpoints de autenticación (login)
app.MapAuthEndpoints();

app.MapProfesoresEndpoints();
app.MapGenerosEndpoints();
app.MapTiposCedulaEndpoints();

app.Run();

public partial class Program { }
