using System.Text;
using FluentValidation;
using Kanban.Api;
using Kanban.Application.Behaviors;
using Kanban.Application.Contracts;
using Kanban.Infrastructure.Auth;
using Kanban.Infrastructure.Idempotency;
using Kanban.Infrastructure.Persistence;
using Kanban.Infrastructure.Realtime;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PerformanceOptions>(
    builder.Configuration.GetSection(PerformanceOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexion 'Postgres'. Definala con ConnectionStrings__Postgres.");

builder.Services.AddDbContext<KanbanDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IKanbanDbContext>(provider => provider.GetRequiredService<KanbanDbContext>());
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSignalR();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IIdempotencyStore, MemoryIdempotencyStore>();

var applicationAssembly = typeof(IKanbanDbContext).Assembly;

builder.Services
    .AddControllers()
    .ConfigureApplicationPartManager(manager =>
        manager.ApplicationParts.Add(new AssemblyPart(applicationAssembly)));

builder.Services.AddMediatR(configuration =>
    configuration.RegisterServicesFromAssembly(applicationAssembly));

builder.Services.AddValidatorsFromAssembly(applicationAssembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));

const string PermissiveCors = "flowboard-permissive";

builder.Services.AddCors(options => options.AddPolicy(
    PermissiveCors,
    policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException(
        $"Falta la seccion de configuracion '{JwtOptions.SectionName}'.");

if (Encoding.UTF8.GetByteCount(jwtOptions.Secret) < JwtOptions.MinimumSecretBytes)
{
    throw new InvalidOperationException(
        $"La clave 'Jwt:Secret' debe tener al menos {JwtOptions.MinimumSecretBytes} bytes. " +
        "Definala con la variable de entorno Jwt__Secret.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.Headers.WWWAuthenticate = "Bearer";

                await WriteApiErrorAsync(
                    context.Response,
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    "No esta autenticado. Envie un token valido en la cabecera Authorization.")
                    .ConfigureAwait(false);
            },
            OnForbidden = context => WriteApiErrorAsync(
                context.Response,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "No tiene permisos para realizar esta operacion.")
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Flowboard Backend API",
        Version = "v1",
        Description = "Gestion del ciclo de vida de proyectos agiles (HU-001)."
    });

    options.TagActionsBy(api => new[]
    {
        api.RelativePath?.Split('/').Skip(1).FirstOrDefault() ?? "default"
    });

    var applicationXml = Path.Combine(
        AppContext.BaseDirectory,
        $"{applicationAssembly.GetName().Name}.xml");

    if (File.Exists(applicationXml))
    {
        options.IncludeXmlComments(applicationXml);
    }

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT en la cabecera Authorization. Unica via aceptada: " +
                      "un token enviado por query string, cuerpo o cookie se ignora."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors(PermissiveCors);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Flowboard v1"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<BoardHub>("/hubs/board");

await app.RunAsync();

/// <summary>
/// Punto de entrada de la Api.
/// </summary>
public partial class Program
{
    /// <summary>
    /// Escribe un cuerpo de error con el formato estandar de la Api (FR-026).
    /// </summary>
    private static Task WriteApiErrorAsync(
        HttpResponse response,
        int statusCode,
        string error,
        string message)
    {
        response.StatusCode = statusCode;

        return response.WriteAsJsonAsync(
            new ApiError(statusCode, error, message, Details: null),
            options: null,
            contentType: "application/json");
    }
}
