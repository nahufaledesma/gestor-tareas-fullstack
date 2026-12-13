using GestorTareas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorTareas.Api.Data;

// El DbContext es la "puerta" a la base de datos: cada DbSet es una tabla.
// Las opciones (proveedor SQL Server + cadena de conexión) llegan por inyección de dependencias desde Program.cs.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const int DemoUserId = 1;

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    // Convenciones globales: se aplican a TODAS las propiedades de un tipo, en todas las entidades.
    // SQL Server (datetime2) no guarda si una fecha es UTC o local; al leerla, .NET la marca como "Unspecified"
    // y el JSON sale sin la "Z" final. Este conversor guarda siempre en UTC y marca como UTC al leer.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    // Fluent API: reglas del modelo que EF no puede deducir solo por convención.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).IsRequired().HasMaxLength(100);
            user.Property(u => u.Email).IsRequired().HasMaxLength(200);
            user.HasIndex(u => u.Email).IsUnique();   // no puede haber dos usuarios con el mismo email
            user.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);

            // Seed: usuario demo para asignar tareas mientras no haya login.
            // Los valores deben ser fijos (nada de DateTime.UtcNow) para que la migración sea estable.
            user.HasData(new User
            {
                Id = DemoUserId,
                Name = "Usuario Demo",
                Email = "demo@gestortareas.local",
                PasswordHash = string.Empty,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });

        modelBuilder.Entity<TaskItem>(task =>
        {
            task.ToTable("Tasks");
            task.Property(t => t.Title).IsRequired().HasMaxLength(200);
            task.Property(t => t.Description).HasMaxLength(1000);

            // Relación 1 a N: una tarea tiene un usuario; un usuario tiene muchas tareas.
            // Cascade: si se borra un usuario, se borran sus tareas.
            task.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
