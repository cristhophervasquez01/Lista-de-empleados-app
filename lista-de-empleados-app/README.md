# Lista de empleados

Aplicación de consola en C# que administra empleados con Entity Framework Core y SQLite. Spectre.Console se utiliza para la interfaz.

## Requisitos

- .NET SDK 10
- Windows con soporte para consolas interactivas

## Ejecutar

Desde la carpeta del proyecto:

```powershell
dotnet run
```

## Funciones

- Ver empleados
- Buscar empleados por Id
- Agregar empleados
- Eliminar empleados
- Salir

## Base de datos

La aplicación utiliza `Database/empleados-ef.db`, creada por `AppDbContext` si todavía no existe. La base anterior `Database/empleados .db` se conserva sin cambios.

## Arquitectura

`Models/` contiene la entidad `Empleado`; `Database/AppDbContext` configura SQLite; `Repository/ListaRepository` realiza las consultas y operaciones con LINQ y `DbContext`; y `Services/` delega la persistencia. La aplicación busca y elimina por Id, y no solicita cédula ni teléfono. Esos campos permanecen solo como compatibilidad con el esquema SQLite existente; no se muestran ni se solicitan.
