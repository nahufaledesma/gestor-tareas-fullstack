using System.Text;
using GestorTareas.Api.Configuration;
using GestorTareas.Api.Data;
using GestorTareas.Api.Models;
using GestorTareas.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1) Registro de servicios (inyección de dependencias) ----------

builder.Services.AddControllers()
    // Si el JSON está mal formado, no incluir el mensaje interno del parser (muestra nombres de clases de C#).
    .AddJsonOptions(options => options.AllowInputFormatterExceptionMessages = false);

// Formato estándar (ProblemDetails) para todas las respuestas de error.
builder.Services.AddProblemDetails();

// EF Core con SQL Server. La cadena se lee de appsettings.json -> "ConnectionStrings:DefaultConnection".
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Scoped = una instancia por request HTTP (igual que el DbContext que usa).
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Singleton = una única instancia para toda la app: estos dos no guardan datos de cada request.
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

// Sección "Jwt". ValidateOnStart: si falta la clave o es corta, la API no arranca (mejor que fallar en el primer login).
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .Validate(jwt => Encoding.UTF8.GetByteCount(jwt.Key) >= JwtOptions.MinKeyBytes,
        $"Jwt:Key debe tener al menos {JwtOptions.MinKeyBytes} bytes.")
    .ValidateOnStart();

// Autenticación: cómo se valida el token que llega en el header "Authorization: Bearer ...".
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        bearer.MapInboundClaims = false;   // conservar los nombres originales de los claims ("sub", "email")
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero      // por defecto se toleran 5 minutos extra después del vencimiento
        };
    });
builder.Services.AddAuthorization();

// Swagger: genera el documento OpenAPI a partir de los controladores y ofrece una UI para probarlos.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Botón "Authorize": se pega el token y Swagger lo envía en cada pedido.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pegá solo el token que devuelve POST /api/auth/login (sin escribir \"Bearer\")."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

// ---------- 2) Pipeline HTTP (middlewares, en orden) ----------

// Va primero para capturar las excepciones de todo lo que sigue: responde 500 sin detalles (el error queda en el log).
app.UseExceptionHandler();
// Completa con ProblemDetails las respuestas de error sin cuerpo, como el 401 de [Authorize].
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();     // expone /swagger/v1/swagger.json
    app.UseSwaggerUI();   // expone la interfaz en /swagger
}

app.UseHttpsRedirection();

app.UseAuthentication();  // ¿quién sos? (lee y valida el token)
app.UseAuthorization();   // ¿podés pasar? (aplica [Authorize])

app.MapControllers();

app.Run();
