# Task Board Management System

A modern, real-time task management application built with Blazor Server, ASP.NET Core, and PostgreSQL.

## Overview

**Task Board** provides teams with a lightweight, collaborative task board for managing project workflows. Features include:

- **Project Management**: Create and organize projects
- **Kanban Board**: Visual task management with drag-and-drop (To Do → In Progress → Done)
- **Real-time Updates**: Powered by SignalR for instant synchronization across connected clients
- **REST API**: Complete API for integrations and automation
- **Structured Logging & Observability**: Built-in tracing, metrics, and logging

## Quick Start

**Prerequisites**: .NET 9 SDK, Docker (or Docker Desktop)

### 1. Clone and setup

```bash
git clone <repo-url>
cd speckit-workshop
```

### 2. Restore and run

```bash
dotnet restore
dotnet run --project src/TaskBoard/TaskBoard.csproj
```

The app will start on `https://localhost:5001` (dev) or `https://localhost:7000` (Blazor).

### 3. Open in browser

Navigate to `https://localhost:7000` (or the displayed URL) to see the app.

For complete setup, usage examples, and API documentation, see **[`specs/main/quickstart.md`](specs/main/quickstart.md)**.

## Development

### Project Structure

```
src/
├── TaskBoard/           # Blazor Server app + API controllers
│   ├── Controllers/     # API endpoints
│   ├── Data/            # EF Core DbContext & entities
│   ├── Pages/           # Blazor pages
│   ├── Services/        # Business logic
│   └── Hubs/            # SignalR hubs
tests/
├── unit/                # Unit tests
└── integration/         # Integration tests with TestContainers
```

### Running Tests

```bash
# All tests
dotnet test

# Unit tests only
dotnet test --filter "Unit"

# Integration tests (requires Docker)
dotnet test --filter "Integration"
```

### Code Quality

The project uses:

- **dotnet-format**: Automatic code formatting (run before commits)
- **Roslyn Analyzers**: Static analysis enabled by default
- **EditorConfig**: Consistent coding styles across editors
- **GitHub Actions CI**: Formatting, build, and test validation on PRs

To check formatting locally:

```bash
dotnet format --verify-no-changes
```

## Architecture

### Data Model

- **Project**: Container for tasks; owned by a user
- **Task**: Individual work item with title, description, status (To Do / In Progress / Done), and position
- **Notification**: Event log for task updates (optional, for audit trails)

### Key Components

- **TaskBoardDbContext**: EF Core data layer
- **ProjectService / TaskService**: Business logic layer
- **ProjectsController / TasksController / NotificationsController**: REST API
- **BoardHub**: SignalR hub for real-time updates
- **NotificationService**: Broadcasts task events to clients

### External Services

- **PostgreSQL**: Primary data store
- **SignalR**: Real-time client-server communication
- **Serilog**: Structured logging
- **OpenTelemetry**: Distributed tracing & metrics

## Documentation

- **[Implementation Plan](specs/main/plan.md)**: Technical architecture and decisions
- **[Data Model](specs/main/data-model.md)**: Entity definitions and relationships
- **[Research](specs/main/research.md)**: Technical research and constraints
- **[API Contract](specs/main/contracts/openapi.yaml)**: OpenAPI specification
- **[Quickstart Guide](specs/main/quickstart.md)**: Detailed setup and usage instructions

## Contributing

1. Create a feature branch: `git checkout -b feature/your-feature`
2. Make your changes and commit: `git commit -am "Add your feature"`
3. Run tests: `dotnet test`
4. Push and create a Pull Request

## License

[Add license information here]

## Support

For issues, questions, or feature requests, open a GitHub issue or contact the team.

---

**Status**: MVP development in progress. See [tasks.md](specs/main/tasks.md) for implementation roadmap.
