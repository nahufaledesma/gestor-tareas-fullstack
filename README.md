# Gestor de Tareas (Full Stack)

[Español](#español) · [English](#english)

---

## Español

### Qué es
Aplicación full stack de gestión de tareas. Por ahora incluye la API REST del backend, con registro, login con JWT y CRUD de tareas por usuario.

### Estado
**Semana 2 de 5.**

Semana 1:
- API en ASP.NET Core organizada en capas: Controllers, Services, Data, Models y DTOs.
- Entity Framework Core con SQL Server y migraciones (tablas `Users` y `Tasks`).
- CRUD completo de tareas, documentado y probado con Swagger.
- Fechas de creación y actualización en UTC (ISO 8601 con `Z`); la fecha límite es solo un día (`yyyy-MM-dd`).

Semana 2:
- Registro y login con JWT válido por 60 minutos. Las contraseñas se guardan con hash (`PasswordHasher`).
- Cada usuario ve, edita y borra solo sus tareas. Una tarea ajena responde 404, igual que una inexistente.
- Validación de los datos de entrada y errores en formato ProblemDetails, sin detalles internos.
- La clave de firma del JWT se guarda en user-secrets, fuera del repositorio.

### Stack
- .NET 10 / ASP.NET Core Web API (controladores)
- Entity Framework Core 10 + SQL Server Express
- Autenticación JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`)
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

# 4. Generar la clave que firma los JWT y guardarla en user-secrets (ejecutar en Git Bash)
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project backend/GestorTareas.Api

# 5. Levantar la API
dotnet run --project backend/GestorTareas.Api
```

El paso 4 es obligatorio: sin `Jwt:Key`, o con una clave de menos de 32 bytes, la API no arranca. La clave queda en tu perfil de usuario, no en el repositorio. `Issuer`, `Audience` y la duración del token están en la sección `Jwt` de `appsettings.json`.

Swagger queda disponible en **http://localhost:5026/swagger**. Para probar los endpoints de tareas:
1. Creá una cuenta con `POST /api/auth/register`.
2. Iniciá sesión con `POST /api/auth/login` y copiá el valor de `token`.
3. Tocá **Authorize** y pegá el token, sin escribir `Bearer`.

La cadena de conexión está en `backend/GestorTareas.Api/appsettings.json` y usa autenticación de Windows contra `localhost\SQLEXPRESS`:

```
Server=localhost\SQLEXPRESS;Database=GestorTareasDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Si tu SQL Server tiene otro nombre de instancia, cambiá `Server=` antes del paso 3.

### Endpoints

**Autenticación** (públicos)

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| POST | `/api/auth/register` | Crea una cuenta | 201, 400, 409 |
| POST | `/api/auth/login` | Devuelve un JWT y su vencimiento | 200, 400, 401 |

Los dos reciben el mismo cuerpo:

```json
{
  "email": "ana@example.com",
  "password": "una-clave-segura"
}
```

En el registro, la contraseña debe tener entre 8 y 128 caracteres. Si el login falla, el mensaje no indica si el error está en el correo electrónico o en la contraseña.

**Tareas** (requieren el header `Authorization: Bearer <token>`; sin un token válido responden 401)

| Método | Ruta | Descripción | Respuestas |
|---|---|---|---|
| GET | `/api/tasks` | Lista las tareas del usuario (las más nuevas primero) | 200, 401 |
| GET | `/api/tasks/{id}` | Devuelve una tarea | 200, 401, 404 |
| POST | `/api/tasks` | Crea una tarea | 201, 400, 401 |
| PUT | `/api/tasks/{id}` | Actualiza una tarea | 204, 400, 401, 404 |
| DELETE | `/api/tasks/{id}` | Elimina una tarea | 204, 401, 404 |

Ejemplo de cuerpo para `POST /api/tasks`:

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
A full stack task management application. It currently includes the backend REST API, with sign-up, JWT login and per-user task CRUD.

### Status
**Week 2 of 5.**

Week 1:
- ASP.NET Core API organized in layers: Controllers, Services, Data, Models and DTOs.
- Entity Framework Core with SQL Server and migrations (`Users` and `Tasks` tables).
- Full task CRUD, documented and tested with Swagger.
- Creation and update timestamps in UTC (ISO 8601 with a trailing `Z`); the due date is a plain day (`yyyy-MM-dd`).

Week 2:
- Sign-up and login with a JWT valid for 60 minutes. Passwords are stored hashed (`PasswordHasher`).
- Each user can only see, edit and delete their own tasks. Someone else's task returns 404, just like one that doesn't exist.
- Input validation, and errors in ProblemDetails format without internal details.
- The JWT signing key is kept in user-secrets, outside the repository.

### Stack
- .NET 10 / ASP.NET Core Web API (controllers)
- Entity Framework Core 10 + SQL Server Express
- JWT authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`)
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

# 4. Generate the JWT signing key and store it in user-secrets (run this in Git Bash)
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project backend/GestorTareas.Api

# 5. Run the API
dotnet run --project backend/GestorTareas.Api
```

Step 4 is required: without `Jwt:Key`, or with a key shorter than 32 bytes, the API won't start. The key is stored in your user profile, not in the repository. `Issuer`, `Audience` and the token lifetime are in the `Jwt` section of `appsettings.json`.

Swagger is available at **http://localhost:5026/swagger**. To try the task endpoints:
1. Create an account with `POST /api/auth/register`.
2. Log in with `POST /api/auth/login` and copy the `token` value.
3. Click **Authorize** and paste the token, without typing `Bearer`.

The connection string lives in `backend/GestorTareas.Api/appsettings.json` and uses Windows authentication against `localhost\SQLEXPRESS`:

```
Server=localhost\SQLEXPRESS;Database=GestorTareasDb;Trusted_Connection=True;TrustServerCertificate=True;
```

If your SQL Server instance has a different name, change `Server=` before step 3.

### Endpoints

**Authentication** (public)

| Method | Route | Description | Responses |
|---|---|---|---|
| POST | `/api/auth/register` | Create an account | 201, 400, 409 |
| POST | `/api/auth/login` | Return a JWT and its expiration time | 200, 400, 401 |

Both take the same body:

```json
{
  "email": "ana@example.com",
  "password": "a-strong-password"
}
```

When signing up, the password must be 8 to 128 characters long. If login fails, the message doesn't say whether the email or the password was wrong.

**Tasks** (require the `Authorization: Bearer <token>` header; without a valid token they return 401)

| Method | Route | Description | Responses |
|---|---|---|---|
| GET | `/api/tasks` | List the user's tasks (newest first) | 200, 401 |
| GET | `/api/tasks/{id}` | Get one task | 200, 401, 404 |
| POST | `/api/tasks` | Create a task | 201, 400, 401 |
| PUT | `/api/tasks/{id}` | Update a task | 204, 400, 401, 404 |
| DELETE | `/api/tasks/{id}` | Delete a task | 204, 401, 404 |

Example `POST /api/tasks` body:

```json
{
  "title": "Learn EF Core",
  "description": "Migrations and DbContext",
  "dueDate": "2026-12-20"
}
```

`PUT` takes the same fields plus `isCompleted` (true/false). `title` is required (max 200 characters); `description` is optional (max 1000); `dueDate` is an optional date without time (`yyyy-MM-dd`).
