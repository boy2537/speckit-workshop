# Quickstart

Prerequisites: .NET 9 SDK, Docker (or Docker Desktop for local Postgres)

## 1. Clone and navigate to repo

```bash
cd TaskBoard
```

## 2. Restore dependencies

```bash
dotnet restore
```

## 3. Run locally with Aspire orchestration

Aspire handles starting Postgres, the API, and Blazor Server together:

```bash
dotnet run --project src/TaskBoard.AppHost/TaskBoard.AppHost.csproj
```

This will:
- Start a Postgres container (via Aspire)
- Apply EF Core migrations
- Start the REST API on `https://localhost:7001/api`
- Start the Blazor Server frontend on `https://localhost:7000`

Open your browser to `https://localhost:7000` to view the app.

## 4. Create a project and add tasks

1. On the Projects page, click "New Project".
2. Enter a project name and click "Create".
3. Click the project to open the board.
4. Click "New Task" and add a task title.
5. Drag the task between columns (To Do → In Progress → Done) to see real-time updates.

## 5. Run tests

```bash
# Unit tests
dotnet test src/TaskBoard.Api.Tests/

# All tests (unit + integration)
dotnet test
```

## API Usage Examples

### Create a Project

```bash
curl -X POST http://localhost:7001/api/projects \
  -H "Content-Type: application/json" \
  -d '{
    "name": "My Project",
    "description": "A sample project"
  }'
```

### List Projects

```bash
curl http://localhost:7001/api/projects
```

### Get a Project by ID

```bash
curl http://localhost:7001/api/projects/{id}
```

### Create a Task

```bash
curl -X POST http://localhost:7001/api/projects/{projectId}/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "title": "My Task",
    "description": "Task description",
    "status": "ToDo"
  }'
```

### List Tasks for a Project

```bash
curl http://localhost:7001/api/projects/{projectId}/tasks
```

### Update Task Status

```bash
curl -X PUT http://localhost:7001/api/tasks/{taskId} \
  -H "Content-Type: application/json" \
  -d '{
    "status": "InProgress"
  }'
```

### Get a Single Task

```bash
curl http://localhost:7001/api/tasks/{taskId}
```

## WebSocket Real-Time Updates

Connect to the SignalR hub at `wss://localhost:7001/hubs/board` for real-time task updates:

```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl("https://localhost:7001/hubs/board")
  .withAutomaticReconnect()
  .build();

connection.on("NotifyTaskStatusChanged", (projectId, taskId, newStatus) => {
  console.log(`Task ${taskId} status changed to ${newStatus}`);
});

await connection.start();
```

## Notes

- The Postgres database is managed by Aspire; connection strings are configured automatically.
- Real-time updates via SignalR are delivered to all connected browsers automatically.
- Environment variables can override Aspire settings (e.g., `POSTGRES_PASSWORD`, `API_PORT`).
- For detailed API documentation, see [OpenAPI Specification](contracts/openapi.yaml).

