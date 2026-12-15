using Microsoft.EntityFrameworkCore;
using ProyectoTarea.Database;
using ProyectoTarea.Models;

namespace ProyectoTarea.Repository;

public class ListaRepository(AppDbContext dbContext) {
  private readonly AppDbContext _dbContext = dbContext;

  public List<Empleado> FindAll() {
    return _dbContext.Empleados
      .AsNoTracking()
      .OrderBy(empleado => empleado.Id)
      .ToList();
  }

  public Empleado? FindById(int id) {
    return _dbContext.Empleados
      .AsNoTracking()
      .FirstOrDefault(empleado => empleado.Id == id);
  }

  public bool Delete(int id) {
    Empleado? empleado = _dbContext.Empleados
      .FirstOrDefault(empleado => empleado.Id == id);
    if (empleado is null) {
      return false;
    }

    _dbContext.Empleados.Remove(empleado);
    return _dbContext.SaveChanges() > 0;
  }

  public bool Create(Empleado empleado) {
    empleado.Uuid = Guid.NewGuid().ToString();
    var entry = _dbContext.Entry(empleado);
    entry.Property<string>("Cedula").CurrentValue = empleado.Uuid;
    entry.Property<string>("Telefono").CurrentValue = string.Empty;

    _dbContext.Empleados.Add(empleado);
    return _dbContext.SaveChanges() > 0;
  }
}
