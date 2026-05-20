# 📋 Project & Task Management API

---

## 🏗️ Architecture Overview

The system is designed using **Clean Architecture**, ensuring strict separation of concerns, high testability, and independence from external frameworks, databases, or UI implementations.

```text
📁 src/
├── 📁 ProjectAndTaskManagement.Domain/
│   ├── 📁 Entities/
│   │   ├── 📁 Base/
│   │   └── 📁 Projects/
│   ├── 📁 Enums/
│   │   └── 📁 Projects/
│   └── 📁 Interfaces/
├── 📁 ProjectAndTaskManagement.Application/
│   ├── 📁 Common/
│   │   ├── 📁 Behaviors/
│   │   ├── 📁 Caching/
│   │   ├── 📁 Exceptions/
│   │   └── 📁 Models/
│   ├── 📁 Configurations/
│   ├── 📁 Dtos/
│   │   ├── 📁 Authentication/
│   │   ├── 📁 Projects/
│   │   └── 📁 Tasks/
│   ├── 📁 Features/
│   │   ├── 📁 Authentication/
│   │   ├── 📁 Projects/
│   │   └── 📁 Tasks/
│   ├── 📁 Interfaces/
│   └── 📁 Routes/
├── 📁 ProjectAndTaskManagement.Infrastructure/
│   ├── 📁 Data/
│   │   ├── 📁 Configurations/
│   │   ├── 📁 Migrations/
│   │   └── 📁 Seeders/
│   ├── 📁 Repositories/
│   └── 📁 Services/
└── 📁 ProjectAndTaskManagement.WebApi/
    ├── 📁 Controllers/
    │   └── 📁 Base/
    └── 📁 Middlewares/
```

### Layer Breakdown

1. **Domain Layer (`ProjectAndTaskManagement.Domain`)**
   - The core of the system containing enterprise business rules, domain entities, enums, and interfaces.
   - Contains audit-enabled entities (`FullAuditedEntity`) tracking creation, modification, and deletion (soft delete).
   - Zero external dependencies on third-party libraries or frameworks.

2. **Application Layer (`ProjectAndTaskManagement.Application`)**
   - Orchestrates the application logic and defines the workflows.
   - Implements **CQRS (Command Query Responsibility Segregation)** using **MediatR**.
   - Performs automatic input validation via a custom MediatR pipeline behavior (`ValidationBehavior`) and **FluentValidation**.
   - Standardizes communication shapes using **DTOs** and a generic **Result/ApiResponse** wrapper.

3. **Infrastructure Layer (`ProjectAndTaskManagement.Infrastructure`)**
   - Implements interfaces defined in Domain and Application layers.
   - Manages data access via **Entity Framework Core** and a configured **SQL Server** instance.
   - Implements the **Repository and Unit of Work Patterns** to abstract database operations.
   - Provides user authentication and role management using **ASP.NET Core Identity** and **JWT Bearer Tokens**.
   - Integrates **Redis** as a distributed cache to minimize database load for read queries.

4. **Web API / Presentation Layer (`ProjectAndTaskManagement.WebApi`)**
   - The entry point of the application exposing RESTful HTTP endpoints.
   - Integrates **Swagger/OpenAPI** configured to support JWT Bearer authorization.
   - Implements a central, non-blocking **Global Exception Handler** using the .NET 9 `IExceptionHandler` middleware.

---


## 🚀 Setup & Run Instructions

You can spin up the entire application stack (API, MS SQL Server, and Redis) either through Docker Compose (highly recommended) or by running it locally.

### Method A: Run via Docker Compose (Recommended)

Make sure you have [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running on your machine.

1. Clone or navigate to the project root directory containing the `docker-compose.yml` file.
2. Run the following command in your terminal:
   ```bash
   docker compose up --build
   ```
3. Docker will automatically:
   - Pull the MS SQL Server 2022 and Redis alpine images.
   - Spin up SQL Server (port `1433`) and Redis (port `6379`) with container health checks.
   - Build the API container, wait for SQL Server and Redis to become healthy, and launch the API on port `8080`.
   - Apply pending database migrations and seed default values automatically.
4. Access the API's interactive Swagger UI at: **[http://localhost:8080/swagger](http://localhost:8080/swagger)**

---

### Method B: Run Locally (dotnet CLI)

#### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/) running locally (default port `1433`)
- [Redis Server](https://redis.io/download/) running locally (default port `6379`)

#### Execution Steps

1. **Configure Connection Strings:**
   Open `src/ProjectAndTaskManagement.WebApi/appsettings.json` and adjust the connection parameters if they differ from your local setup:
   ```json
   "ConnectionStrings": {
     "Default": "Server=localhost,1433;Database=PMDB;User Id=sa;Password=K7#mQ9!vX2$zP;TrustServerCertificate=True;"
   },
   "Redis": {
     "Configuration": "localhost:6379,password=8kJ863}&Xddj",
     "InstanceName": "ProjectAndTaskManagement:",
     "DefaultCacheDurationInMinutes": 60
   }
   ```

2. **Restore Dependencies:**
   Run the following in the project root:
   ```bash
   dotnet restore
   ```

3. **Run the API Application:**
   Start the WebApi project directly:
   ```bash
   dotnet run --project src/ProjectAndTaskManagement.WebApi
   ```
   *(The application will automatically apply all EF migrations to the configured database and seed default data on startup. There is no need to manually run `database update`).*

4. **Verify Application Startup:**
   Observe the terminal logs. Once running, access the local swagger interface (typically hosted on `http://localhost:5044/swagger` or the port shown in your terminal output).

---

## 🔒 Seeding & Authentication Details

Upon startup, the system automatically checks and seeds roles and a default **Administrator** user.

### Default Administrator Credentials
* **Username:** `admin`
* **Email:** `admin@projecttasks.local`
* **Password:** `Admin@123`

### Using Authentication in Swagger:
1. Call the **Login** endpoint `/api/v1/auth/login` using the admin credentials or a registered user's credentials.
2. Copy the token string returned under the `"data"` field of the response.
3. Click the **Authorize** button at the top right of the Swagger page.
4. Enter `Bearer <your_token>` (replace `<your_token>` with your copied JWT) and click **Authorize**.
5. You can now execute protected endpoints under the authentication context.

---