<!--
Sync Impact Report
- Version change: none -> 1.0.0
- Modified principles: (added) Code Quality; Testing Standards; User Experience Consistency; Performance Requirements; Observability & Versioning
- Added sections: standardized governance and constraints
- Removed sections: none
- Templates requiring updates:
	- .specify/templates/plan-template.md ✅ updated
	- .specify/templates/spec-template.md ⚠ pending
	- .specify/templates/tasks-template.md ⚠ pending
	- .specify/templates/checklist-template.md ⚠ pending
	- .specify/templates/agent-file-template.md ⚠ pending
- Follow-up TODOs: none
-->

# Speckit Workshop Constitution

## Core Principles

### 1. Code Quality (NON-NEGOTIABLE)
All code merged into `main` MUST be clear, maintainable, and reviewable. The repository MUST provide configured tooling for style and static analysis (e.g., `.editorconfig`, `prettier`, `black`, `eslint`, or language equivalents). Pull requests MUST be limited to a single logical change and include a concise design note for non-trivial decisions. Production code MUST NOT contain unchecked `TODO` or `FIXME` markers; such items require an associated tracked issue.

Rationale: High-quality code reduces maintenance cost, reduces cognitive load for reviewers, and improves onboarding speed.

### 2. Test-First & Testing Standards (NON-NEGOTIABLE)
Tests are required. New features and bug fixes MUST include tests that verify behavior: unit tests for business logic, integration tests for interactions, and contract tests where modules or services interoperate. Tests MUST run in CI and be reproducible locally. Critical modules SHOULD aim for a coverage target (e.g., 80% for core logic) with documented exceptions. Test-driven development (Red-Green-Refactor) is the expected workflow for feature work.

Rationale: Tests are the primary safety net enabling safe refactoring and reliable releases.

### 3. User Experience Consistency
User-facing changes MUST follow project UX standards: consistent copy, error messaging, accessibility basics (keyboard navigation, semantic markup, descriptive labels), and shared design tokens. Every feature spec MUST include acceptance criteria describing the user journey and measurable success criteria. UI/CLI changes MUST include a short UX review note in the PR describing regressions considered and test coverage for the main user flows.

Rationale: Consistent UX reduces user confusion, lowers support load, and increases product trust.

### 4. Performance Requirements
Performance expectations MUST be defined when relevant (latency p95/p99 targets, throughput, memory budgets). Features likely to affect performance MUST include benchmarks or profiling evidence prior to merge. CI or pre-release checks SHOULD include lightweight performance smoke tests for sensitive paths. Document capacity constraints (for example: <200ms p95 or <100MB memory for a module) in the plan; deviations require explicit approval.

Rationale: Explicit performance requirements make trade-offs visible and protect service reliability.

### 5. Observability & Versioning
Production services and libraries MUST expose structured logs and metrics; distributed traces are REQUIRED where useful for diagnosing cross-service flows. Releases MUST use semantic versioning (MAJOR.MINOR.PATCH). MAJOR bumps require migration guidance and a deprecation window. Breaking changes MUST be documented, announced, and accompanied by compatibility tests and a migration plan.

Rationale: Observability shortens mean-time-to-resolution; semantic versioning sets clear compatibility expectations.

## Additional Constraints & Standards

- Security: Secret material MUST NOT be committed to source control. Security fixes MUST include a risk note; high-severity fixes can follow an expedited approval process.
- Accessibility: User-facing interfaces MUST meet baseline accessibility practices; partial compliance MUST include an explicit remediation plan.
- Supported Platforms: Supported runtimes and platforms MUST be listed in project docs; CI MUST validate builds for declared targets.
- Dependency Policy: Dependencies MUST be reviewed for license and security; major dependency upgrades require a migration plan.

## Development Workflow & Quality Gates

- Pull Requests: All changes MUST be reviewed by at least one approver besides the author. Larger or cross-cutting changes require two reviewers, including a component owner where appropriate.
- CI Gates: PRs MUST pass linting, unit tests, and integration tests (as applicable) prior to merge. Contract checks and performance smoke tests SHOULD run for cross-service changes.
- Release Process: Follow semantic versioning; changelogs MUST call out breaking changes, migration steps, and notable performance or observability changes.
- Rollback & Feature Flags: Risky changes SHOULD use feature flags and clear rollback steps; emergency hotfixes to `main` MUST be minimal and followed by post-hoc review.

## Governance

Amendments: Proposed amendments MUST be submitted as a PR or spec that: (1) explains the rationale, (2) lists affected sections, and (3) provides a migration plan for affected projects. Amendments require approval by project maintainers and a 7-day review window. For urgent security fixes, a fast-track by two maintainers is acceptable.

Versioning Policy: The Constitution follows semantic versioning. MINOR bumps add new principles or materially expand guidance; PATCH bumps clarify wording or fix typos. MAJOR bumps indicate incompatible governance changes.

Compliance & Review: PRs affecting runtime behavior, tests, UX, or performance MUST include a short Constitution Compliance checklist indicating which principles are impacted and how they are satisfied. CI SHOULD include a lightweight check that enforces required gates.

**Version**: 1.0.0 | **Ratified**: 2025-11-17 | **Last Amended**: 2025-11-17
