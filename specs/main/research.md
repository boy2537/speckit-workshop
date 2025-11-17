# Phase 0 Research: Decisions for Task Board Management System

This document records decisions to resolve open questions from the implementation plan.

## Decision: Backend Framework & Runtime
- Decision: Use .NET 9 with Aspire for service orchestration.
- Rationale: Aspire simplifies multi-service orchestration (Blazor + API + Postgres); built-in logging and configuration; aligns with enterprise requirements for real-time multi-user systems.
- Alternatives considered: Node.js/Express (simpler but less native support for real-time patterns); Go (good performance but weaker Blazor integration).

## Decision: Frontend Technology
- Decision: Use Blazor Server for interactive UI with drag-and-drop support.
- Rationale: Blazor Server enables real-time updates via SignalR out of the box; built-in form validation; C# shared between frontend and backend; strong support for interactive components.
- Alternatives considered: React/Vue (good for drag-and-drop but requires separate REST client); plain HTML/JS (less interactive, manual real-time implementation).

## Decision: Database
- Decision: Use Postgres (hosted locally via Docker/Aspire container service).
- Rationale: Postgres offers strong ACID guarantees, JSON support, and scales well for multi-user scenarios. Aspire simplifies local Postgres setup.
- Alternatives considered: SQLite (fine for single-user but not suitable for concurrent multi-user); SQL Server (enterprise but heavier setup).

## Decision: Real-Time Communication
- Decision: Use SignalR for real-time updates (task status changes broadcast to all connected clients).
- Rationale: SignalR is the idiomatic choice in .NET ecosystem; handles WebSocket fallbacks; integrates seamlessly with Blazor Server and Aspire.
- Alternatives considered: WebSockets directly (more boilerplate); Server-Sent Events (one-way; insufficient for bidirectional updates).

## Decision: Data Access
- Decision: Use Entity Framework Core 9 with async patterns.
- Rationale: EF Core provides type-safe LINQ queries, change tracking, and automatic migrations. Native Postgres support via Npgsql.
- Alternatives considered: Dapper (lower-level control but more boilerplate); raw ADO.NET (error-prone).

## Decision: Testing Strategy
- Decision: Use `xUnit` for unit tests; `TestContainers` for integration tests with real Postgres.
- Rationale: xUnit is standard in .NET ecosystem. TestContainers ensures integration tests run against real Postgres, not mocks; provides realistic performance data.
- Alternatives considered: NUnit (equivalent, minor API differences); MSTest (slower, less flexible).

## Decision: API Design
- Decision: REST API exposed separately from Blazor pages; both consume same backend services. Full OpenAPI contract provided.
- Rationale: Enables future mobile clients, external integrations, and clear separation of concerns. OpenAPI contract ensures API stability and documentation.
- Alternatives considered: RPC-only (less flexible); gRPC (overkill for task board; REST more discoverable).

## Performance & Observability
- Decision: SignalR real-time latency target <500ms. DB queries target <50ms. Structured logging via ILogger.
- Rationale: 500ms is imperceptible for task board UX (drag-and-drop feedback). 50ms ensures snappy API responses. Aspire provides ILogger hooks natively.

## Security & Data
- Decision: Store connection strings in Aspire AppSettings (local development) or environment variables (CI/production). Postgres credentials never hardcoded.
- Rationale: Aspire's configuration system handles secrets securely; prevents accidental commits.

## Quicknotes
- Aspire handles container orchestration, so `docker-compose` is not needed for local dev.
- CI will run `dotnet test` to execute all unit + integration tests against a containerized Postgres instance.
- Local dev: run `dotnet run --project TaskBoard.AppHost` to start all services.



