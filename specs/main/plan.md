# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., Python 3.11, Swift 5.9, Rust 1.75 or NEEDS CLARIFICATION]  
**Primary Dependencies**: [e.g., FastAPI, UIKit, LLVM or NEEDS CLARIFICATION]  
**Storage**: [if applicable, e.g., PostgreSQL, CoreData, files or N/A]  
**Testing**: [e.g., pytest, XCTest, cargo test or NEEDS CLARIFICATION]  
**Target Platform**: [e.g., Linux server, iOS 15+, WASM or NEEDS CLARIFICATION]
**Project Type**: [single/web/mobile - determines source structure]  
**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]  
**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]  
**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- Gates determined by the project Constitution. At minimum, the plan MUST document how it satisfies the
  following checks before Phase 0 research completes and again after Phase 1 design:
  - **Code Quality**: linters/formatters configured, static analysis enabled, and approach to maintainability described.
  - **Testing**: required test types (unit/integration/contract), local reproducibility, and CI test plan.
  - **User Experience**: acceptance criteria, accessibility considerations, and brief UX review notes for user-facing changes.
  - **Performance**: measurable performance targets (p95/p99, throughput, resource budgets) or an explicit statement that performance is not applicable.
  - **Observability**: logging/metrics/tracing approach and how the feature will be monitored in production.

  The `Constitution Check` block in each plan MUST be completed and rationales provided for any deviations.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
# [REMOVE IF UNUSED] Option 1: Single project (DEFAULT)
src/
├── models/
├── services/
├── cli/
└── lib/

tests/
````markdown
# Implementation Plan: Task Board (Blazor Server)

**Branch**: `main` | **Date**: 2025-11-17 | **Spec**: `specs/main/spec.md`
**Input**: Feature specification from `specs/main/spec.md`

## Summary

Deliver an MVP Blazor Server task-board app with Projects and Tasks stored in Postgres, real-time updates via SignalR, and REST API endpoints for integrations. The MVP implements viewing projects, a drag-and-drop board (To Do / In Progress / Done), create/edit task flows, and basic observability and tests.

## Technical Context

**Language/Version**: .NET 9 (C# 12)  
**Primary Dependencies**: Blazor Server, ASP.NET Core, SignalR, Entity Framework Core 9, Serilog (structured logging), Polly (resilience), .NET Aspire for orchestration  
**Storage**: PostgreSQL (single-instance for MVP; DB connection via `DATABASE_URL`)  
**Testing**: xUnit for unit tests; integration tests using `Microsoft.AspNetCore.Mvc.Testing` (TestServer) and TestContainers (Postgres) in CI; Playwright for critical E2E smoke tests where practical  
**Target Platform**: Linux (Docker) and Windows dev machines; container-first deployment (OCI images)  
**Project Type**: Web application — Blazor Server app that serves UI and exposes API controllers for integrations.  
**Performance Goals**: Real-time update delivery within 500ms p95 for local/typical networks; dev startup &lt;10s.  
**Constraints**: Support ~100 concurrent users for MVP on a single Postgres instance; last-write-wins for conflicting edits; accessibility baseline WCAG 2.1 AA.  
**Scale/Scope**: MVP for small teams (100 concurrent users, ~10 projects, up to 10k tasks over time). Future work will document scaling with SignalR backplanes, caching, and DB sharding as needed.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Code Quality**: Tooling will include `.editorconfig`, `dotnet format`, and Roslyn analyzers configured as part of the solution. Pull requests must include a concise design note for non-trivial changes; CI will run `dotnet format` and fail on style violations. Unresolved `TODO`/`FIXME` items are not permitted without a tracked issue reference.

- **Testing**: Unit tests (xUnit) are required for domain logic and EF Core repositories. Integration tests run in CI using TestContainers (Postgres) to provide a reproducible DB environment. End-to-end smoke tests for critical flows (task create, drag/drop) will be added using Playwright in a separate workflow. Tests must be runnable locally and in CI.

- **User Experience**: Acceptance criteria from the spec are included; all interactive UI components will use semantic markup and keyboard-accessible interactions for drag-and-drop where possible. Accessibility checks (axe / Playwright accessibility assertions) are in the test plan; PRs must include a UX review note when UI components change.

- **Performance**: The stated target is 500ms p95 for real-time updates. We'll add a CI smoke test that measures latency for a simulated update path (server-side instrumentation + lightweight client script). Measured deviations will produce an actionable ticket.

- **Observability**: Implement structured logging with Serilog, expose metrics (Prometheus-compatible) and basic traces via OpenTelemetry. SignalR events and API errors will be instrumented. Dashboards/alerts are out-of-scope for Phase 1 but a monitoring README will document required metrics and traces.

Rationale: All gates are actionable with established .NET ecosystem tools; no gate exceptions required at this stage.

## Project Structure

### Documentation (this feature)

```text
specs/main/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
└── tasks.md
```

### Source Code (repository root)

```text
src/
├── TaskBoard/            # Blazor Server app + API controllers
│   ├── Controllers/
│   ├── Data/             # EF Core DbContext + Migrations
│   ├── Pages/            # Blazor pages and components
│   └── Services/         # domain services (task management, notifications)
└── tests/
    ├── unit/
    └── integration/
```

**Structure Decision**: Use a Blazor Server single-project layout (`src/TaskBoard`) that contains UI pages, API controllers, and data layer. Tests live under `src/tests` separated by concern.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| n/a | n/a | n/a |

````
