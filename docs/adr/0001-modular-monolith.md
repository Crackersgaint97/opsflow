# ADR-0001: Use a modular monolith

- Status: Accepted
- Date: 2026-08-17

## Decision

OpsFlow will be implemented as a modular monolith: one ASP.NET Core deployable with explicit domain and application boundaries, one PostgreSQL database, and a separate React/TypeScript frontend.

## Why

The core workflow is transactional and crosses customers, jobs, technicians, and billing. A modular monolith keeps local development, deployment, debugging, and testing proportional to the product while still demonstrating maintainable architecture.

## Consequences

Positive:

- Simple local Docker Compose setup
- Straightforward end-to-end integration tests
- Clear ownership of business rules
- Lower operational overhead for a portfolio project

Trade-offs:

- Modules share a process and database
- Scaling is initially at application level rather than per module
- Future extraction would require preserving module contracts and event boundaries
