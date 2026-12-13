# Gestor de Tareas (Full Stack)

[Español](#español) · [English](#english)

---

## Español

### Qué es
Aplicación full stack de gestión de tareas. Por ahora incluye la API REST del backend, con el CRUD de tareas (sin autenticación todavía).

### Estado
**Semana 1 de 5.** Hecho en esta etapa:
- API en ASP.NET Core organizada en capas: Controllers, Services, Data, Models y DTOs.
- Entity Framework Core con SQL Server y migración inicial (tablas `Users` y `Tasks`, con un usuario demo).
- CRUD completo de tareas, documentado y probado con Swagger.
- Fechas de creación y actualización en UTC (ISO 8601 con `Z`); la fecha límite es solo un día (`yyyy-MM-dd`).

Todavía no hay login: todas las tareas se asignan al usuario demo.

### Stack
- .NET 10 / ASP.NET Core Web API (controladores)
- Entity Framework Core 10 + SQL Server Express
- Swagger (Swashbuckle) para documentar y probar la API

### Cómo correrlo en local

**Requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download), SQL Server Express (instancia `SQLEXPRESS`) y Git.

```bash
# 1. Clonar el repositorio
git clone https://github.com/nahufaledesma/gestor-tareas-fullstack.git
cd gestor-tareas-fullstack

# 2. Restaurar las herramientas locales (instala dotnet-ef, definido en dotnet-tools.json)
dotnet tool restore

# 3. Crear la base de datos aplicando las migraciones
dotnet ef database update --project backend/GestorTareas.Api

# 4. Levantar la API
dotnet run --project backend/GestorTareas.Api
```

Swagger queda disponible en **http://localhost:5026/swagger**.

La cadena de conexión está en `backend/GestorTareas.Api/appsettings.json` y usa autenticación de Windows contra `localhost\SQLEXPRESS`:

```
Server=localhost\SQLEXPRESS;Database=GestorTareasDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Si tu SQL Server tiene otro nombre de instancia, cambiá `Server=` antes del paso 3.

### Endpoints

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/tasks` | Lista todas las tareas (las más nuevas primero) | 200 |
| GET | `/api/tasks/{id}` | Devuelve una tarea | 200, 404 |
| POST | `/api/tasks` | Crea una tarea | 201, 400 |
| PUT | `/api/tasks/{id}` | Actualiza una tarea | 204, 400, 404 |
| DELETE | `/api/tasks/{id}` | Elimina una tarea | 204, 404 |

Ejemplo de cuerpo para `POST`:

```json
{
  "title": "Estudiar EF Core",
  "description": "Migraciones y DbContext",
  "dueDate": "2026-12-20"
}
```

`PUT` usa los mismos campos y además `isCompleted` (true/false). `title` es obligatorio (máximo 200 caracteres), `description` es opcional (máximo 1000) y `dueDate` es una fecha sin hora (`yyyy-MM-dd`), opcional.

---

## English

### What it is
A full stack task management application. It currently includes the backend REST API with task CRUD (no authentication yet).

### Status
**Week 1 of 5.** Done so far:
- ASP.NET Core API organized in layers: Controllers, Services, Data, Models and DTOs.
- Entity Framework Core with SQL Server and an initial migration (`Users` and `Tasks` tables, with a demo user).
- Full task CRUD, documented and tested with Swagger.
- Creation and update timestamps in UTC (ISO 8601 with a trailing `Z`); the due date is a plain day (`yyyy-MM-dd`).

There is no login yet: every task is assigned to the demo user.

### Stack
- .NET 10 / ASP.NET Core Web API (controllers)
- Entity Framework Core 10 + SQL Server Express
- Swagger (Swashbuckle) to document and try out the API

### Running locally

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download), SQL Server Express (`SQLEXPRESS` instance) and Git.

```bash
# 1. Clone the repository
git clone https://github.com/nahufaledesma/gestor-tareas-fullstack.git
cd gestor-tareas-fullstack

# 2. Restore local tools (installs dotnet-ef, defined in dotnet-tools.json)
dotnet tool restore

# 3. Create the database by applying the migrations
dotnet ef database update --project backend/GestorTareas.Api

# 4. Run the API
dotnet run --project backend/GestorTareas.Api
```

Swagger is available at **http://localhost:5026/swagger**.

The connection string lives in `backend/GestorTareas.Api/appsettings.json` and uses Windows authentication against `localhost\SQLEXPRESS`:

```
Server=localhost\SQLEXPRESS;Database=GestorTareasDb;Trusted_Connection=True;TrustServerCertificate=True;
```

If your SQL Server instance has a different name, change `Server=` before step 3.

### Endpoints

| Method | Route | Description | Responses |
|---|---|---|---|
| GET | `/api/tasks` | List all tasks (newest first) | 200 |
| GET | `/api/tasks/{id}` | Get one task | 200, 404 |
| POST | `/api/tasks` | Create a task | 201, 400 |
| PUT | `/api/tasks/{id}` | Update a task | 204, 400, 404 |
| DELETE | `/api/tasks/{id}` | Delete a task | 204, 404 |

Example `POST` body:

```json
{
  "title": "Learn EF Core",
  "description": "Migrations and DbContext",
  "dueDate": "2026-12-20"
}
```

`PUT` takes the same fields plus `isCompleted` (true/false). `title` is required (max 200 characters); `description` is optional (max 1000); `dueDate` is an optional date without time (`yyyy-MM-dd`).
