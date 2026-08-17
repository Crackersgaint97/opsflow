# OpsFlow architecture overview

## Context

OpsFlow manages operational work for a service business. The important path is a traceable workflow, not a collection of disconnected CRUD screens:

```mermaid
flowchart LR
    customer[Customer] --> site[Service Site]
    site --> job[Job / Work Order]
    job --> assign[Technician Assignment]
    assign --> status[Status History]
    status --> record[Work Record]
    record --> billing[Quote / Invoice]
    job --> audit[Audit Log]
    billing --> audit
```

## Deployment shape

```mermaid
flowchart TB
    browser[React Admin UI] --> api[ASP.NET Core API]
    api --> db[(PostgreSQL)]
    api --> integrations[External Integrations]
    api --> telemetry[OpenTelemetry Collector]
    telemetry --> observability[Metrics / Logs / Traces]
```

The application is a modular monolith. Modules share one deployment and database, but communicate through explicit application contracts and domain events. This keeps the system easy to run and explain while preserving boundaries that can evolve later.

## Initial modules

- Identity and access
- Customers and sites
- Jobs and work orders
- Billing
- Audit and activity history
- Integrations

## Cross-cutting rules

- Every write has validation and authorization at the application boundary.
- Important state changes create an audit entry with actor, timestamp, entity, old value, and new value.
- Collection endpoints use stable pagination and explicit filtering.
- Errors use one documented problem-details shape.
- Webhooks are idempotent by provider event ID and safe to retry.
- Health endpoints distinguish process liveness from dependency readiness.
