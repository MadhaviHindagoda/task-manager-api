# Task Manager API

A RESTful Task Management API built with ASP.NET Core 10, demonstrating Clean Architecture, JWT authentication, and Entity Framework Core.

## Tech Stack

- **Framework:** ASP.NET Core 10 (Web API)
- **Database:** SQL Server with Entity Framework Core
- **Authentication:** JWT Bearer tokens with BCrypt password hashing
- **Documentation:** Swagger / OpenAPI
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, API layers)

## Features

- User registration and login with secure password hashing
- JWT-based authentication and authorization
- Full CRUD operations for tasks
- Each user can only access their own tasks
- Interactive API documentation via Swagger UI

## Architecture

This project follows Clean Architecture principles with clear separation of concerns across four layers. Dependencies only ever point downward — each layer depends on the layer beneath it, and the Domain layer at the core has no dependencies at all.

![Clean Architecture diagram showing TaskManager.API depending on TaskManager.Infrastructure, which depends on TaskManager.Application, which depends on TaskManager.Domain](docs/architecture.png)

**TaskManager.Domain** contains entities and enums, with no dependencies on any other project.

**TaskManager.Application** contains DTOs, interfaces, and business logic. It depends only on Domain.

**TaskManager.Infrastructure** contains EF Core configuration, repositories, and the JWT/authentication implementation. It depends on Domain and Application.

**TaskManager.API** contains controllers and application startup configuration. It depends on Application and Infrastructure.

This keeps business logic isolated from frameworks and makes the codebase easier to test and maintain.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB works for local development)
- Visual Studio 2026 (or any IDE supporting .NET)

### Setup

Clone the repository:

```bash
git clone https://github.com/MadhaviHindagoda/task-manager-api.git
cd task-manager-api
```

Configure your JWT secret using User Secrets:

```bash
cd TaskManager.API
dotnet user-secrets set "Jwt:Secret" "your-own-secret-key-here-min-32-chars"
```

Apply database migrations:

```bash
dotnet ef database update --project TaskManager.Infrastructure --startup-project TaskManager.API
```

Run the project:

```bash
dotnet run --project TaskManager.API
```

Open Swagger UI at `https://localhost:7205/swagger`

## API Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|--------------|----------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and receive JWT | No |
| GET | `/api/tasks` | Get all tasks for current user | Yes |
| GET | `/api/tasks/{id}` | Get a specific task | Yes |
| POST | `/api/tasks` | Create a new task | Yes |
| PUT | `/api/tasks/{id}` | Update an existing task | Yes |
| DELETE | `/api/tasks/{id}` | Delete a task | Yes |

## Authentication

After logging in, include the JWT token in the `Authorization` header of every request:

```
Authorization: Bearer <your-token-here>
```

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
