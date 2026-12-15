using ProyectoTarea.Models;
using ProyectoTarea.Services;
using Spectre.Console;

namespace ProyectoTarea.Screens;

public class MainScreen(GestorService gestorService) {
  private readonly GestorService _gestorService = gestorService;

  private readonly (string Text, int Value)[] choices = [
    ("1. Ver empleados", 1),
    ("2. Buscar empleado por Id", 2),
    ("3. Agregar empleado", 3),
    ("4. Eliminar empleado", 4),
    ("5. Salir", 0),
  ];

  public void ShowUI() {
    AnsiConsole.Clear();

    var figlet = new FigletText("Lista de empleados") {
      Color = Color.Green,
      Justification = Justify.Center
    };

    AnsiConsole.Write(figlet);

    while (true) {
      var prompt = new SelectionPrompt<(string Text, int Value)>()
        .Title("Indica una acción a realizar:")
        .AddChoices(choices)
        .HighlightStyle("DarkViolet_1")
        .WrapAround()
        .UseConverter(choice => choice.Text);

      var option = AnsiConsole.Prompt(prompt);

      switch (option.Value) {
        case 1:
          MostrarEmpleados();
          break;

        case 2:
          BuscarEmpleado();
          break;

        case 3:
          AgregarEmpleado();
          break;

        case 4:
          EliminarEmpleado();
          break;

        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[DarkViolet_1]¡Fin del programa![/]");
          return;
      }
    }
  }

  private void MostrarEmpleados() {
    AnsiConsole.Clear();
    List<Empleado> empleados = _gestorService.FindAll();

    if (empleados.Count == 0) {
      AnsiConsole.MarkupLine("[DarkOrange]¡No hay empleados para mostrar![/]");
      return;
    }

    var table = new Table();
    table.AddColumn("Id");
    table.AddColumn("Nombre");
    table.AddColumn("Cargo");
    table.AddColumn("Departamento");
    table.AddColumn("Horario");

    foreach (Empleado empleado in empleados) {
      table.AddRow(
        empleado.Id.ToString(),
        empleado.Nombre,
        empleado.Cargo,
        empleado.Departamento,
        empleado.Horario
      );
    }

    AnsiConsole.Write(table);
  }

  private void BuscarEmpleado() {
    AnsiConsole.Clear();
    int id = AnsiConsole.Ask<int>("Indica el Id del empleado: ");
    Empleado? empleado = _gestorService.FindById(id);

    if (empleado is null) {
      AnsiConsole.MarkupLine("\n[red]Empleado no encontrado![/]\n");
      return;
    }

    AnsiConsole.MarkupLine(
      $"[green]{empleado.Nombre}[/] — Id: {empleado.Id}, Cargo: {empleado.Cargo}, " +
      $"Departamento: {empleado.Departamento}, Horario: {empleado.Horario}"
    );
  }

  private void EliminarEmpleado() {
    AnsiConsole.Clear();

    if (_gestorService.FindAll().Count == 0) {
      AnsiConsole.MarkupLine("[DarkOrange]¡No hay empleados para eliminar![/]");
      return;
    }

    int id = AnsiConsole.Ask<int>("Indica el Id del empleado que quieres eliminar: ");
    AnsiConsole.WriteLine("");

    if (!AnsiConsole.Confirm("¿Estás seguro?")) {
      AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
      return;
    }

    if (_gestorService.Delete(id)) {
      AnsiConsole.MarkupLine("\n[DarkViolet_1]Empleado eliminado![/]\n");
      return;
    }

    AnsiConsole.MarkupLine("\n[red]Empleado no encontrado![/]\n");
  }

  private void AgregarEmpleado() {
    AnsiConsole.Clear();

    string nombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Nombre del empleado: [/]");
    string cargo = AnsiConsole.Ask<string>("[DarkGoldenrod]Cargo: [/]");
    string departamento = AnsiConsole.Ask<string>("[DarkGoldenrod]Departamento: [/]");
    string horario = AnsiConsole.Ask<string>("[DarkGoldenrod]Horario: [/]");

    var empleado = new Empleado {
      Nombre = nombre,
      Cargo = cargo,
      Departamento = departamento,
      Horario = horario
    };

    if (!AnsiConsole.Confirm("¿Estás seguro?")) {
      AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
      return;
    }

    if (_gestorService.Create(empleado)) {
      AnsiConsole.MarkupLine("\n[DarkViolet_1]Empleado agregado![/]\n");
      return;
    }

    AnsiConsole.MarkupLine("\n[red]No fue posible agregar el empleado![/]\n");
  }
}
