using GestorTareas.Api.Data;
using GestorTareas.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1) Registro de servicios (inyección de dependencias) ----------

builder.Services.AddControllers();

// EF Core con SQL Server. La cadena se lee de appsettings.json -> "ConnectionStrings:DefaultConnection".
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Scoped = una instancia por request HTTP (igual que el DbContext que usa).
builder.Services.AddScoped<ITaskService, TaskService>();

// Swagger: genera el documento OpenAPI a partir de los controladores y ofrece una UI para probarlos.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- 2) Pipeline HTTP (middlewares, en orden) ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();     // expone /swagger/v1/swagger.json
    app.UseSwaggerUI();   // expone la interfaz en /swagger
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
