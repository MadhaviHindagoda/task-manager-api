# Task Manager API

A RESTful Task Management API built with ASP.NET Core 10, demonstrating Clean Architecture, JWT authentication, and Entity Framework Core.

---

## Tech Stack

- **Framework:** ASP.NET Core 10 (Web API)
- **Database:** SQL Server with Entity Framework Core
- **Authentication:** JWT Bearer Tokens with BCrypt Password Hashing
- **Documentation:** Swagger / OpenAPI
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, API)

---

## Features

- User registration and login with secure password hashing
- JWT-based authentication and authorization
- Full CRUD operations for task management
- User-specific task access control
- Interactive API documentation using Swagger UI
- Clean Architecture implementation for maintainability and scalability

---

## Architecture

This project follows **Clean Architecture** principles with clear separation of concerns across four layers.

### TaskManager.Domain

Contains:

- Entities
- Enums
- Domain models

**Dependencies:** None

---

### TaskManager.Application

Contains:

- DTOs
- Interfaces
- Business logic
- Application services

**Dependencies:**

- TaskManager.Domain

---

### TaskManager.Infrastructure

Contains:

- Entity Framework Core configuration
- Database context
- Repository implementations
- JWT authentication services
- Password hashing services

**Dependencies:**

- TaskManager.Domain
- TaskManager.Application

---

### TaskManager.API

Contains:

- Controllers
- Middleware
- Dependency injection configuration
- Application startup configuration

**Dependencies:**

- TaskManager.Application
- TaskManager.Infrastructure

---

### Dependency Flow

```text
API
 ↓
Infrastructure
 ↓
Application
 ↓
Domain
```

Dependencies flow in one direction only, keeping business logic isolated from frameworks and external concerns. This makes the application easier to test, maintain, and extend.

---

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB is sufficient for local development)
- Visual Studio 2026 (or any IDE that supports .NET 10)

---

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/MadhaviHindagoda/task-manager-api.git
cd task-manager-api
```

### 2. Configure JWT Secret

Navigate to the API project and configure User Secrets:

```bash
cd TaskManager.API

dotnet user-secrets set "Jwt:Secret" "your-own-secret-key-here-min-32-chars"
```

### 3. Apply Database Migrations

```bash
dotnet ef database update \
  --project TaskManager.Infrastructure \
  --startup-project TaskManager.API
```

### 4. Run the Application

```bash
dotnet run --project TaskManager.API
```

---

## API Documentation

After starting the application, open Swagger UI:

```text
https://localhost:7205/swagger
```

Swagger provides interactive documentation and allows testing endpoints directly from the browser.

---

## API Endpoints

| Method | Endpoint | Description | Authentication |
|----------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and receive JWT token | No |
| GET | `/api/tasks` | Retrieve all tasks for the authenticated user | Yes |
| GET | `/api/tasks/{id}` | Retrieve a specific task | Yes |
| POST | `/api/tasks` | Create a new task | Yes |
| PUT | `/api/tasks/{id}` | Update an existing task | Yes |
| DELETE | `/api/tasks/{id}` | Delete a task | Yes |

---

## Authentication

After a successful login, include the JWT token in the `Authorization` header of every protected request:

```http
Authorization: Bearer <your-token-here>
```

### Example

```http
GET /api/tasks HTTP/1.1
Host: localhost:7205
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

---

## Security Features

- BCrypt password hashing
- JWT Bearer authentication
- User-specific authorization
- Protected API endpoints
- Secure secret management using User Secrets

---

## Future Improvements

- Refresh token support
- Role-based authorization
- Pagination and filtering
- Unit and integration testing
- Docker support
- Logging and monitoring

---

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for more information.
