using Microsoft.EntityFrameworkCore;
using ApiTareas.Models;

namespace ApiTareas.Data;

public class ApiTareasDbContext : DbContext
{
    public ApiTareasDbContext(DbContextOptions<ApiTareasDbContext> options) : base(options)
    {
    }

    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.Property(e => e.Titulo).IsRequired();
            entity.Property(e => e.Prioridad).IsRequired();
            entity.Property(e => e.Estado).IsRequired();
        });
    }
}
