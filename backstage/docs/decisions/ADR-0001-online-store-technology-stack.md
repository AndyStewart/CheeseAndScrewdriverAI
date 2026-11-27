# ADR-0001: Online Store Technology Stack

## Status

Accepted

## Date

2026-11-27

## Context

The project needs a frontend and persistent data storage for an online store. Familiar technologies will help the team start development quickly and reduce the effort needed to learn a new stack.

## Decision

We will build the online store frontend with Blazor, use SQL Server for data storage, and use Entity Framework as the object-relational mapper between the application and database.

## Consequences

The team can use familiar technologies to begin development quickly. The stack also keeps frontend development and data access within the .NET ecosystem.

The project will depend on the chosen frameworks and SQL Server, including the operational and potential licensing costs of running the database. Entity Framework will simplify data access but will still require attention to query performance and database schema changes.

The Blazor hosting and rendering model and deployment details remain to be decided.

## Alternatives considered

No alternatives were recorded as evaluated.

## Related changes

- Code: N/A. No application code has been added yet.
- Docs: [Decision index](index.md).
- Tests: N/A. This decision does not itself change application behavior.
