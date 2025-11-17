description: "Task list for Task Board Management System (Blazor Server + Postgres)"
## Tasks: Task Board Management System

**Input**: Design documents from `specs/main/` (`plan.md`, `spec.md`, `data-model.md`, `contracts/openapi.yaml`, `research.md`)

## Format rules
- Tasks use the strict checklist format: `- [ ] T### [P] [US#] Description with file path`
- `[P]` indicates parallelizable (independent file-level work).  
- `Story` labels (`[US1]`, `[US2]`, ...) are required for user-story-scoped tasks.  

---

## Phase 1: Setup (Shared infrastructure)
Purpose: Initialize repository, tooling, and CI required by the Constitution.

- [X] T001 Create solution and project layout [P]
  - Create `src/TaskBoard/` Blazor Server app and `src/TaskBoard.sln` solution file
  - Files: `src/TaskBoard/`, `src/TaskBoard.sln`

- [X] T002 Add formatting and analyzer tooling [P]
  - Add `.editorconfig`, `Directory.Build.props` enabling Roslyn analyzers, and `dotnet-tools.json` with `dotnet-format` entry
  - Files: `.editorconfig`, `Directory.Build.props`, `dotnet-tools.json`

- [X] T003 Add CI skeleton and workflows [P]
  - Add GitHub Actions workflow to run formatting, `dotnet test`, and integration tests on PRs
  - File: `.github/workflows/ci.yml`

- [X] T004 Add development README and quickstart [P]
  - Ensure `specs/main/quickstart.md` exists and add top-level `README.md` with `dotnet run` instructions pointing to `specs/main/quickstart.md`
  - Files: `README.md`, `specs/main/quickstart.md`

---

## Phase 2: Foundational (Blocking prerequisites)
Purpose: Core backend, DB migrations, and base services required before UI work.

- [X] T101 [P] [Foundational] Implement EF Core DbContext and entities
  - Implement `src/TaskBoard/Data/TaskBoardDbContext.cs` and entity classes per `specs/main/data-model.md` (Project, Task, Notification)
  - Files: `src/TaskBoard/Data/TaskBoardDbContext.cs`, `src/TaskBoard/Data/Entities/*.cs`

- [X] T102 Create initial EF Core migration and SQL schema scripts
  - Create migrations and ensure they run against Postgres; add `src/TaskBoard/Data/Migrations/` and `scripts/init-db.ps1` for local dev
  - Files: `src/TaskBoard/Data/Migrations/`, `scripts/init-db.ps1`

- [X] T103 Implement repository/services layer [P]
  - Implement `src/TaskBoard/Services/ProjectService.cs` and `TaskService.cs` with async methods: List, Get, Create, Update
  - Files: `src/TaskBoard/Services/ProjectService.cs`, `src/TaskBoard/Services/TaskService.cs`

- [X] T104 Implement SignalR hub and notification service
  - Implement `src/TaskBoard/Hubs/BoardHub.cs` and `src/TaskBoard/Services/NotificationService.cs` to broadcast task events
  - Files: `src/TaskBoard/Hubs/BoardHub.cs`, `src/TaskBoard/Services/NotificationService.cs`

- [X] T105 Implement API controllers and routing
  - Add `src/TaskBoard/Controllers/ProjectsController.cs`, `src/TaskBoard/Controllers/TasksController.cs`, `src/TaskBoard/Controllers/NotificationsController.cs` following `specs/main/contracts/openapi.yaml`
  - Files: `src/TaskBoard/Controllers/*.cs`

- [X] T106 Add configuration and secrets handling [P]
  - Add `src/TaskBoard/appsettings.Development.json`, support `DATABASE_URL` env var, and `src/TaskBoard/Program.cs` configuration for Aspire and docker-compose compatibility
  - Files: `src/TaskBoard/appsettings.Development.json`, `src/TaskBoard/Program.cs`

- [X] T107 Add structured logging, metrics, and tracing (observability)
  - Wire Serilog, OpenTelemetry, and a Prometheus metrics exporter basic configuration in `src/TaskBoard/Program.cs`
  - Files: `src/TaskBoard/Logging/*.cs`, `src/TaskBoard/Program.cs`

- [X] T108 Create DB integration test harness (non-parallel)
  - Add integration test project `src/tests/integration/` that uses TestContainers for Postgres and runs migrations before tests
  - Files: `src/tests/integration/IntegrationFixture.cs`, `src/tests/integration/ProjectApiTests.cs`

---

## Phase 3: User Story 1 — View and manage projects (Priority: P1)
Goal: List projects and open a project's task board.

- [ ] T201 [US1] Implement Projects list API endpoint [P]
  - Ensure `GET /api/projects` in `src/TaskBoard/Controllers/ProjectsController.cs` returns paginated list with `id`, `name`, `description`
  - Files: `src/TaskBoard/Controllers/ProjectsController.cs`

- [ ] T202 [US1] Implement Projects page and navigation [P]
  - Add Blazor page `src/TaskBoard/Pages/Projects.razor` showing list of projects and link to board pages
  - Files: `src/TaskBoard/Pages/Projects.razor`, `src/TaskBoard/Shared/ProjectCard.razor`

- [ ] T203 [US1] Implement server-side project retrieval and DTOs
  - Add DTOs in `src/TaskBoard/DTOs/ProjectDto.cs` and map entities to DTOs in ProjectService
  - Files: `src/TaskBoard/DTOs/ProjectDto.cs`, `src/TaskBoard/Services/ProjectService.cs`

- [ ] T204 [US1] Integration test: projects list loads (non-parallel)
  - Integration test in `src/tests/integration/ProjectApiTests.cs` asserting `GET /api/projects` returns seeded projects
  - Files: `src/tests/integration/ProjectApiTests.cs`

---

## Phase 4: User Story 2 — View and manage tasks with drag-and-drop (Priority: P1)
Goal: Show board for a project and support moving tasks between columns with real-time updates.

- [ ] T301 [US2] Implement Tasks endpoints for a project [P]
  - `GET /api/projects/{projectId}/tasks`, `POST /api/projects/{projectId}/tasks`, `PUT /api/tasks/{id}` must be implemented in `TasksController`
  - Files: `src/TaskBoard/Controllers/TasksController.cs`

- [ ] T302 [US2] Implement Task board Blazor page and components [P]
  - `src/TaskBoard/Pages/Board.razor`, components `Column.razor`, `TaskCard.razor`; implement client-side drag-and-drop using HTML5 DnD or a small JS interop helper in `wwwroot/js/dragdrop.js`
  - Files: `src/TaskBoard/Pages/Board.razor`, `src/TaskBoard/Components/Column.razor`, `wwwroot/js/dragdrop.js`

- [ ] T303 [US2] Wire SignalR client & server to broadcast moves [P]
  - On task status/position change, broadcast via `BoardHub` and update other connected clients; implement client-side SignalR listener in `Board.razor`
  - Files: `src/TaskBoard/Hubs/BoardHub.cs`, `src/TaskBoard/Pages/Board.razor`

- [ ] T304 [US2] End-to-end integration test for drag-and-drop (non-parallel)
  - Integration test that simulates status change (via API or SignalR) and asserts other client updated state; place in `src/tests/integration/BoardRealtimeTests.cs`
  - Files: `src/tests/integration/BoardRealtimeTests.cs`

---

## Phase 5: User Story 3 — Create and edit tasks (Priority: P1)
Goal: Provide forms to create and edit tasks and persist changes.

- [ ] T401 [US3] Implement Create Task API and validation [P]
  - `POST /api/projects/{projectId}/tasks` with server-side validation (title required); return 201 with Location header
  - Files: `src/TaskBoard/Controllers/TasksController.cs`

- [ ] T402 [US3] Implement task create/edit UI and dialogs [P]
  - Add `NewTaskDialog.razor`, `EditTaskDialog.razor` components with accessible forms and client-side validation
  - Files: `src/TaskBoard/Components/NewTaskDialog.razor`, `src/TaskBoard/Components/EditTaskDialog.razor`

- [ ] T403 [US3] Integration tests for create→read→realtime flow (non-parallel)
  - Tests that create a task via API, assert it appears on board, and other connected client observes update via SignalR
  - Files: `src/tests/integration/CreateTaskFlowTests.cs`

- [ ] T404 [US3] Accessibility checks for forms and dialogs
  - Add Playwright-based checks (or axe) ensuring labels, ARIA roles, and keyboard navigability for dialogs
  - Files: `src/tests/e2e/accessibility.spec.ts`

---

## Phase 6: Polish & Cross-Cutting Concerns
Purpose: Final improvements that cut across stories.

- [ ] T501 Add request logging and error middleware [P]
  - Implement `src/TaskBoard/Middleware/RequestLoggingMiddleware.cs` and `Middleware/ErrorHandlingMiddleware.cs`
  - Files: `src/TaskBoard/Middleware/*.cs`

- [ ] T502 Add performance smoke test and monitoring README [P]
  - Add a simple latency measurement test for board update path and `docs/monitoring.md`
  - Files: `tests/perf/board_latency_test.cs`, `docs/monitoring.md`

- [ ] T503 Add CI integration tests and artifact publishing [P]
  - Ensure integration tests run in CI using TestContainers and publish test results and coverage
  - Files: `.github/workflows/ci.yml` (updated), `src/tests/*`

- [ ] T504 Documentation: API contract and quickstart [P]
  - Keep `specs/main/contracts/openapi.yaml` updated; add API usage examples to `specs/main/quickstart.md`
  - Files: `specs/main/contracts/openapi.yaml`, `specs/main/quickstart.md`

- [ ] T505 Accessibility audit fixes [P]
  - Fix issues found by Playwright/axe and re-test
  - Files: affected component files under `src/TaskBoard/Pages` and `src/TaskBoard/Components`

---

## Final Phase: Release & Optional Enhancements

- [ ] T601 Add delete task endpoint and UI with confirmation [P]
  - Files: `src/TaskBoard/Controllers/TasksController.cs`, `src/TaskBoard/Components/DeleteTaskConfirm.razor`

- [ ] T602 Add filtering, searching, and paging on board and projects [P]
  - Files: `src/TaskBoard/Services/*`, `src/TaskBoard/Pages/*`

- [ ] T603 Plan for horizontal scaling (SignalR backplane) and Postgres HA (non-parallel)
  - Document steps in `docs/scaling.md`
  - Files: `docs/scaling.md`

---

## Dependencies (story completion order)
- Phase 1 (T001–T004) must complete before Phase 2.
- Phase 2 foundational tasks (T101–T108) must complete before user stories (T201–T404) start.
- User stories can be implemented in parallel once Phase 2 is complete; integration tests that touch the DB or SignalR should run non-parallel against isolated containers.

## Parallel execution examples
- Frontend UI components (`Pages`/`Components`) and backend services (`Controllers`/`Services`) can be implemented in parallel by separate developers (e.g., T202 || T301 || T302).
- Observability and logging (T107) and formatting/analyzers (T002) can be worked on concurrently with service implementation (P flag used).

## Implementation strategy (MVP first)
- MVP scope: implement Project listing (US1), Board view with drag-and-drop and real-time updates (US2), and Create/Edit task flows (US3). Exclude deletes and advanced filtering for MVP.
- Delivery order recommendation: Phase 1 → Phase 2 core DB & services → US1 (projects list) → US2 (board + realtime) → US3 (create/edit forms) → Polish & CI.

## Validation checklist (per Task Generation Rules)
- All user-story-scoped tasks include `[US#]` labels and file paths.
- Each task is a single actionable item that an LLM or engineer can implement.

---

Generated from: `specs/main/spec.md`, `specs/main/plan.md`, `specs/main/data-model.md`, `specs/main/contracts/openapi.yaml`, `specs/main/research.md`

Path: `specs/main/tasks.md`
