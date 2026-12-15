using ProyectoTarea.Models;
using ProyectoTarea.Repository;

namespace ProyectoTarea.Services;

public class GestorService(ListaRepository repository) {
  private readonly ListaRepository _repository = repository;

  public List<Empleado> FindAll() => _repository.FindAll();

  public Empleado? FindById(int id) => _repository.FindById(id);

  public bool Delete(int id) => _repository.Delete(id);

  public bool Create(Empleado empleado) => _repository.Create(empleado);
}