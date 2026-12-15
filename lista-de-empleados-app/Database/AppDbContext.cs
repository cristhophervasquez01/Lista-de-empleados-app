using Microsoft.EntityFrameworkCore;
using ProyectoTarea.Models;

namespace ProyectoTarea.Database;

public class AppDbContext(string dbPath) : DbContext {
  private readonly string _dbPath = Path.GetFullPath(dbPath);

  public DbSet<Empleado> Empleados => Set<Empleado>();

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source={_dbPath}");
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    modelBuilder.Entity<Empleado>(entity => {
      entity.Property<string>("Cedula")
        .HasColumnName("cedula")
        .IsRequired();
      entity.Property<string>("Telefono")
        .HasColumnName("telefono")
        .IsRequired();
      entity.HasIndex("Cedula").IsUnique();
    });
  }

  public void Initialize() {
    string? directory = Path.GetDirectoryName(_dbPath);
    if (!string.IsNullOrEmpty(directory)) {
      Directory.CreateDirectory(directory);
    }

    Database.EnsureCreated();
  }
}
