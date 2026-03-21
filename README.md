# Task Management Platform

A full-stack extensible task management system built with **ASP.NET Core 8 Web API** and **React 19**.

The platform supports multiple task types (Procurement, Development, Hiring) with type-specific workflows, statuses, and custom fields. New task types can be added without modifying any existing code — see [EXTENSIBILITY.md](EXTENSIBILITY.md) for details.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- **SQL Server LocalDB** (included with Visual Studio)

## Backend Setup

1. Open the solution in Visual Studio:
   ```
   TaskManagementApi/TaskManagementApi.sln
   ```

2. The connection string in `appsettings.json` uses LocalDB by default:
   ```json
   "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;"
   ```

3. Run the project (F5 in Visual Studio). On first startup:
   - The database `TaskManagementDb` is created automatically
   - Migrations are applied automatically
   - Three demo users are seeded: **Alice**, **Bob**, **Charlie**

4. The API runs at:
   - HTTP: `http://localhost:5147`
   - HTTPS: `https://localhost:7225`
   - Swagger UI: `http://localhost:5147/swagger`

## Frontend Setup

1. Open a terminal in the `taskmanagementapp` directory:
   ```bash
   cd taskmanagementapp
   npm install
   npm run dev
   ```

2. The app opens at `http://localhost:5173`
   - Vite automatically proxies `/api` requests to the backend at `http://localhost:5147`

## Usage

- **Select a user** from the dropdown to simulate different users
- **Create Task** — choose a task type, enter a title, assign to a user
- **View tasks** — click "My Tasks" to see tasks assigned to the selected user
- **Manage lifecycle** — click a task to view details, then:
  - **Advance** — move forward one status (requires filling in type-specific fields)
  - **Move back** — return to any previous status
  - **Close** — only available at the final status; closed tasks become immutable

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/users` | List all users |
| `GET` | `/api/tasks/types` | Get task type metadata (statuses, required fields) |
| `POST` | `/api/tasks` | Create a new task |
| `GET` | `/api/tasks/{id}` | Get a single task |
| `GET` | `/api/tasks/user/{userId}` | Get tasks assigned to a user |
| `PUT` | `/api/tasks/{id}/status` | Change task status (advance or reverse) |
| `PUT` | `/api/tasks/{id}/close` | Close a task (must be at final status) |

## Project Structure

```
TaskManagement/
├── TaskManagementApi/                # Backend (ASP.NET Core 8)
│   └── TaskManagementApi/
│       ├── Controllers/              # API endpoints
│       ├── Data/                     # EF Core DbContext
│       ├── Migrations/               # Database migrations
│       ├── Models/
│       │   ├── Domain/               # Entity models (TaskItem, User)
│       │   └── DTOs/                 # Request/response objects
│       ├── Services/                 # Business logic (TaskService)
│       ├── TaskTypes/                # Extensibility core
│       │   ├── ITaskTypeDefinition.cs
│       │   ├── TaskTypeRegistry.cs
│       │   ├── ProcurementTaskDefinition.cs
│       │   ├── DevelopmentTaskDefinition.cs
│       │   └── HiringTaskDefinition.cs
│       └── Program.cs
│
└── taskmanagementapp/                # Frontend (React 19 + Vite)
    └── src/
        ├── api/                      # API client layer
        ├── components/               # React components
        ├── App.jsx                   # Main application
        └── App.css                   # Styles
```
