using ProyectoTarea.Services;
using ProyectoTarea.Screens;
using ProyectoTarea.Database;
using ProyectoTarea.Repository;

class Program {
  public static void Main() {
    try {
      string dbPath = FindDatabasePath();
      using var db = new AppDbContext(dbPath);
      db.Initialize();

      var repository = new ListaRepository(db);
      var gestorService = new GestorService(repository);
      var mainScreen = new MainScreen(gestorService);
      mainScreen.ShowUI();
    }
    catch (Exception exception) {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"Error al iniciar la aplicación: {exception.Message}");
      Console.ResetColor();
    }
  }

  private static string FindDatabasePath() {
    foreach (string startPath in new[] {
      Directory.GetCurrentDirectory(),
      AppContext.BaseDirectory
    }) {
      var directory = new DirectoryInfo(startPath);

      while (directory is not null) {
        string candidate = Path.Combine(directory.FullName, "Database", "empleados-ef.db");
        if (Directory.Exists(Path.GetDirectoryName(candidate))) {
          return candidate;
        }

        directory = directory.Parent;
      }
    }

    return Path.Combine(Directory.GetCurrentDirectory(), "Database", "empleados-ef.db");
  }
}