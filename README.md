# Mark

A .NET implementation of the Playwright Mark project — a professional end-to-end testing suite with a full-stack task management application.

## Architecture

```
┌─────────────────┐     HTTP      ┌──────────────────┐     EF Core     ┌──────────┐
│  MarkWeb        │ ────────────> │  MarkApi         │ ─────────────> │ SQLite   │
│  Razor Pages    │    :5001      │  ASP.NET Core    │                │ Database │
│  :5002          │               │  Web API         │                │          │
└─────────────────┘               └──────────────────┘                └──────────┘
        │                               ▲
        │ Browser Automation            │
        ▼                               │
┌──────────────────────────────────────────┐
│  MarkE2ETests                            │
│  Playwright for .NET (NUnit)            │
│  Page Object Model + Fixtures + Helpers │
└──────────────────────────────────────────┘
```

## Technology Stack

| Layer | Technology |
|---|---|
| **Backend API** | ASP.NET Core 8, Entity Framework Core, SQLite, FluentValidation |
| **Frontend** | ASP.NET Core Razor Pages, JavaScript, SweetAlert2 |
| **E2E Testing** | Microsoft.Playwright.NUnit, NUnit 3 |
| **Database** | SQLite (via EF Core) |

## Getting Started

### Prerequisites

- .NET SDK 8.0
- PowerShell or bash

### Clone and Build

```bash
git clone <repo-url>
cd playwright-mark-dotnet

# Build all projects
dotnet build

# Install Playwright browsers (required for tests)
pwsh tests/MarkE2ETests/bin/Debug/net8.0/playwright.ps1 install
# OR: dotnet tool install --global Microsoft.Playwright.CLI
#     playwright install
```

### Run the Application

The application runs as **two separate processes**:

#### Terminal 1 — API Server (port 5001)

```bash
dotnet run --project src/MarkApi
```

#### Terminal 2 — Web App (port 5002)

```bash
dotnet run --project src/MarkWeb
```

Then open `http://localhost:5002` in your browser.

### Run the Tests

```bash
# Run E2E tests (ensure both API and Web are running first)
dotnet test tests/MarkE2ETests
```

## Project Structure

```
├── src/
│   ├── MarkApi/            # ASP.NET Core Web API
│   │   ├── Controllers/    # TasksController, HelperController
│   │   ├── Models/         # TaskItem, DTOs, Validators
│   │   ├── Data/           # AppDbContext
│   │   └── Middleware/     # ExceptionMiddleware
│   └── MarkWeb/            # ASP.NET Core Razor Pages
│       ├── Pages/          # Index.cshtml (task management UI)
│       └── wwwroot/        # CSS, JavaScript
└── tests/
    └── MarkE2ETests/       # Playwright for .NET E2E tests
        ├── Fixtures/       # Test data models and scenarios
        ├── Pages/          # Page Object Model
        └── Helpers/        # API helper utilities
```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/tasks` | List all tasks |
| `POST` | `/tasks` | Create a task |
| `PUT` | `/tasks/{id}/done` | Toggle task completion |
| `DELETE` | `/tasks/{id}` | Delete a task |
| `DELETE` | `/helper/tasks` | Delete all tasks (test helper) |
| `DELETE` | `/helper/tasks/{name}` | Delete task by name (test helper) |

## Test Scenarios

- **Task Creation** — Successfully create, validate required field, detect duplicates
- **Task Updates** — Toggle completion status, verify line-through styling
- **Task Deletion** — Remove tasks, verify they disappear
- **Application Health** — Verify page title and availability
