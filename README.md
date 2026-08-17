# OpsFlow

OpsFlow is a generic SaaS operations platform for service businesses. It is designed as a hiring-quality portfolio project, with one complete workflow from customer intake through job execution, billing, and audit history.

The project is intentionally generic. It contains no confidential customer data, business branding, or copied operational records.

## Product workflow

```text
Customer → Site → Job / Work Order → Technician Assignment
        → Status Updates → Work Record → Quote / Invoice → Audit Log
```

## Planned capabilities

- Customers and service sites
- Jobs and work orders with status history
- Quotes and invoices
- Technicians and role-based access (`admin`, `manager`, `technician`)
- Notes and attachments
- Audit log for important changes
- Idempotent webhook processing and retryable integrations
- Operational health, metrics, logs, and traces

## Architecture

OpsFlow will use a modular monolith: one deployable ASP.NET Core API with clear domain boundaries, backed by PostgreSQL, plus a React/TypeScript administrative interface.

- Backend: ASP.NET Core Web API, current .NET LTS, EF Core, PostgreSQL
- Frontend: React and TypeScript
- Security: JWT authentication and role-based authorization
- Quality: OpenAPI, validation, pagination, consistent errors, unit and integration tests
- Delivery: Docker, Docker Compose, GitHub Actions, Terraform, Kubernetes manifests
- Operations: health checks, structured logs, OpenTelemetry, support runbook, incident postmortem

See [the architecture overview](docs/architecture.md) and [ADR-0001](docs/adr/0001-modular-monolith.md).

## Repository layout

```text
src/
  OpsFlow.Api/             HTTP boundary and composition root
  OpsFlow.Domain/          Domain model and business rules
  OpsFlow.Application/     Use cases, ports, validation, and policies
  OpsFlow.Infrastructure/  EF Core, integrations, persistence, and telemetry
tests/
  OpsFlow.UnitTests/
  OpsFlow.IntegrationTests/
frontend/                  React/TypeScript admin interface
infra/
  terraform/               Cloud infrastructure definitions
  kubernetes/               Deployment manifests
docs/                      Architecture decisions and operational docs
ops/runbooks/              Support and incident procedures
```

## Local development

The runnable API, frontend, database container, and local orchestration are being added incrementally. The intended quick start will be:

```bash
docker compose up --build
```

Until that milestone lands, see the current GitHub Actions workflow for repository validation and follow the issue roadmap for implementation order.

## Engineering roadmap

1. Database model, authentication, and the core job workflow
2. API quality, frontend workflow, and automated tests
3. Docker, Compose, CI, and documentation
4. Health checks, telemetry, incident runbook, and deployment artifacts

## Status

The backend workflow foundation is in place. PostgreSQL persistence, authentication, billing, and the React interface are the next implementation milestones.

## License

This project is released under the MIT License. See [LICENSE](LICENSE).
