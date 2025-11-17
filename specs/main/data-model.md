# Data Model

## Entity: Project

Represents a task board project.

- id: UUID (primary key)
- name: string (required, max 255)
- description: string (optional)
- owner_id: string (required) — user who created the project
- created_at: datetime (UTC)
- updated_at: datetime (UTC)

### Relationships
- Has many: Tasks (one-to-many, cascade delete)
- Has many: ProjectMembers (one-to-many, cascade delete)

---

## Entity: Task

Represents a task on a project board.

- id: UUID (primary key)
- project_id: UUID (required, foreign key to Project)
- title: string (required, max 255)
- description: string (optional)
- status: enum (To Do, In Progress, Done) — default: To Do
- assigned_to_id: string (optional) — user assigned to the task
- position: integer (optional) — order within status column (for drag-and-drop ordering)
- created_at: datetime (UTC)
- updated_at: datetime (UTC)

### Validation Rules
- `title` must be non-empty.
- `status` must be one of: "To Do", "In Progress", "Done".
- `position` must be >= 0 if set.

### State Transitions
- Create: insert new task -> `status` defaults to "To Do"
- Update: modify title, description, status, assigned_to_id, position -> `updated_at` updated
- Delete: remove task (cascade if defined)

---

## Entity: Notification

Represents an event notification for task updates.

- id: UUID (primary key)
- user_id: string (required)
- task_id: UUID (required, foreign key to Task)
- event_type: enum (task_created, task_updated, task_status_changed, task_assigned)
- message: string (optional)
- read: boolean (default: false)
- created_at: datetime (UTC)

### Relationships
- Belongs to: User (implicit, via user_id)
- Belongs to: Task (foreign key)

