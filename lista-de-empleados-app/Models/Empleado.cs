using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProyectoTarea.Models;

[Table("empleado")]
[Index(nameof(Uuid), IsUnique = true)]
public class Empleado {
  [Key]
  [Column("id_empleado")]
  public int Id { get; set; }

  [Column("uuid")]
  [MaxLength(36)]
  public string Uuid { get; set; } = Guid.NewGuid().ToString();

  [Column("nombre")]
  public required string Nombre { get; set; }

  [Column("cargo")]
  public required string Cargo { get; set; }

  [Column("departamento")]
  public required string Departamento { get; set; }

  [Column("horario")]
  public required string Horario { get; set; }
}