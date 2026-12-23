# PideYa - HU-04

Tarea 3 de Análisis y Diseño de Sistemas 1  
Silvia María Mejía Fernández - 202100169

Aplicación ASP.NET Core MVC (.NET 10) para administrar la disponibilidad de los productos del menú en memoria.

## Ejecución

Requisito: SDK de .NET 10.

```bash
dotnet restore
dotnet build
dotnet run
```

- Administración: http://localhost:5080/MenuAdmin/Index
- Menú del estudiante: http://localhost:5080/Menu/Index

## HU-04

| Historia | Acción | Vista / resultado |
|---|---|---|
| HU-04: listar todos los productos | GET MenuAdmin/Index | Views/MenuAdmin/Index.cshtml |
| HU-04: activar o desactivar | POST MenuAdmin/CambiarEstado(id) | Redirección a MenuAdmin/Index |
| HU-04: consultar productos activos | GET Menu/Index | Views/Menu/Index.cshtml |

El catálogo es un servicio singleton en memoria y recupera sus valores iniciales al reiniciar la aplicación.
