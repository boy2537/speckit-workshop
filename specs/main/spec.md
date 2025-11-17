# Feature Specification: Task Board Management System

**Feature Branch**: `main`  
**Created**: 2025-11-17  
**Status**: Draft  
**Input**: User description: ".NET Aspire application with Postgres database. Blazor Server frontend with drag-and-drop task boards and real-time updates. REST APIs for projects, tasks, and notifications."

## User Scenarios & Testing (mandatory)

### User Story 1 - View and manage projects (Priority: P1)
As a project manager, I can view all my projects and switch between them, so I can organize and manage multiple task boards.

Independent Test: Run the app locally; the projects page loads and displays a list of projects; clicking a project loads its board.

Acceptance Scenarios:
1. Given the app is running, When I open `/`, Then I see a list of projects with names and descriptions.
2. Given projects exist, When I click a project, Then the task board for that project loads with its tasks displayed.

---

### User Story 2 - View and manage tasks with drag-and-drop (Priority: P1)
As a user, I can view tasks on a board organized by status (To Do, In Progress, Done), and drag tasks between columns to update their status in real-time.

Independent Test: Create a task, drag it between columns, reload the page, and confirm status persists.

Acceptance Scenarios:
1. Given a project is open, When I view the board, Then I see tasks organized into columns (To Do, In Progress, Done).
2. Given a task exists, When I drag it to another column, Then the status updates immediately on the board and on other clients' views.
3. Given I reload the page, When the board reloads, Then the task remains in the updated column.

---

### User Story 3 - Create and edit tasks (Priority: P1)
As a user, I can create new tasks with a title and description, and edit existing tasks, so I can manage work items.

Independent Test: Create a task via form; edit it; confirm changes persist and appear in real-time to other users.

Acceptance Scenarios:
1. Given the board is displayed, When I click "New Task", Then a form appears allowing me to enter title and description.
2. Given a task exists, When I click it to edit, Then I can modify the title and description and save changes.
3. Given I save a task, Then it appears on the board and other connected clients see the update in real-time.

---

### Edge Cases

- Empty board: the app MUST display a friendly "No tasks yet. Create one to get started" message.
- Concurrent updates: if two users edit the same task simultaneously, the last write wins; a notification alerts the first user of the conflict.
- Network disconnect: tasks created offline are queued and synced when reconnected.

## Requirements (mandatory)

### Functional Requirements
- FR-001: The app MUST provide a Blazor Server frontend with drag-and-drop task board UI (columns: To Do, In Progress, Done).
- FR-002: The app MUST provide REST API endpoints for managing projects, tasks, and notifications.
- FR-003: The app MUST store projects and tasks in a Postgres database.
- FR-004: Real-time updates MUST be pushed to all connected clients when a task is modified (via WebSocket or SignalR).
- FR-005: The app MUST provide a notifications API that broadcasts task updates to subscribed clients.
- FR-006: The app MUST use .NET Aspire for service orchestration and configuration.

### Non-Functional Requirements
- NFR-001: The app MUST use Entity Framework Core for data access.
- NFR-002: Real-time updates MUST be delivered within 500ms of a change.
- NFR-003: The app MUST support at least 100 concurrent users per Postgres instance.
- NFR-004: Accessibility: forms and UI elements MUST follow WCAG 2.1 Level AA standards.
- NFR-005: API responses MUST include proper error handling and validation (400, 404, 500 status codes with descriptive messages).

## Clarifications

### Session 2025-11-17
- Q: Should the app start with a single command or multiple commands? → A: Option A accepted — backend and frontend each run with `npm run dev` in separate terminals (two terminal sessions).
- Q: How should tags be stored in the database? → A: Option A accepted — store as JSON array text (e.g., `["tag1", "tag2"]`); parse on read for easier frontend handling and future extensibility.
- Q: How should empty states and validation errors be handled? → A: Option B accepted — empty state shows "No items yet. Add one to get started"; validation errors return HTTP 400/500 with structured JSON `{error: "field_name", message: "..."}` responses.
- Q: Is 30s startup time a strict requirement or a target? → A: Option A accepted — treat 30s as a target guideline; measure and document actual time during Phase 1; optimize if consistently over but not a hard blocker.
- Q: Should delete and filtering features be in MVP? → A: Option A accepted — out of scope for MVP. Focus on list, create, read, update in User Stories 1–2. Delete and filtering are P3 enhancements (post-launch).

### Tech Stack Update (Session 2025-11-17)
- Technology stack changed from Vite + SQLite to .NET Aspire + Postgres.
- Frontend changed from vanilla HTML/CSS/JS to Blazor Server with drag-and-drop capabilities.
- Backend: REST APIs for Projects, Tasks, and Notifications with real-time updates via SignalR.
- Previous clarifications (Q1-Q5) regarding single-user metadata app no longer apply; task board domain prioritizes real-time multi-user scenarios.

## Success Criteria (mandatory)

### Measurable Outcomes
- SC-001: The Blazor Server app starts with `dotnet run` and is ready to accept connections within 10 seconds on a dev machine.
- SC-002: Drag-and-drop task status updates appear on all connected clients within 500ms (real-time latency target).
- SC-003: The task board displays correctly with drag-and-drop functionality; dropped tasks persist in the database and remain in their new position after page reload.
- SC-004: REST API endpoints return proper HTTP status codes (200, 201, 400, 404, 500) with structured error responses.
- SC-005: Unit tests cover business logic (project/task creation, status updates); integration tests verify end-to-end workflows including real-time updates via SignalR.


