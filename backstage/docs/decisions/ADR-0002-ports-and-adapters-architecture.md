# ADR-0002: Ports and Adapters Architecture

## Status

Accepted

## Date

2026-11-27

## Context

The online store needs a structure that keeps business logic independent of its user interface and persistence technology. The solution uses Blazor, Entity Framework and SQL Server as described in ADR-0001, and Aspire to orchestrate the application locally.

The current solution contains a Blazor web host and an Aspire AppHost, but does not yet contain a domain assembly or repository adapters.

## Decision

We will use a ports and adapters architecture. We will add a domain assembly named `CheeseAndScrewdriver` containing application services, domain entities and the interfaces that define the application's ports.

Primary ports will be interfaces defined and implemented in the domain assembly. The Blazor web host will act as a primary adapter, invoking application behavior through those interfaces rather than depending on persistence details.

Secondary ports will be repository interfaces defined in the domain assembly. Repository adapters will be implemented in the Blazor web host, using Entity Framework and SQL Server. The web host will wire the ports to their implementations; the Aspire AppHost will remain responsible for orchestration.

The domain assembly will contain plain .NET code and POCOs. It will not reference other projects, external packages or application frameworks, including Blazor and Entity Framework. Dependencies will point toward the domain: the web host may reference the domain assembly, but the domain assembly will not reference the host or its adapters.

We will group application code by feature or functional namespace rather than primarily by technical type, keeping the code for a feature together across the solution.

## Consequences

Business logic can be exercised independently of the web host and database, and adapters can change without requiring the domain to depend on their technologies. Feature grouping makes related behavior easier to find.

Port interfaces, adapters and their wiring add code and require discipline to maintain the dependency boundary. Implementing repository adapters in the web host also couples that host to persistence infrastructure.

The existing solution will need a domain assembly and adapters as features are implemented. This decision does not itself add those projects or change application behavior.

## Alternatives considered

No alternatives were recorded as evaluated.

## Related changes

- Code: [Blazor web host](../../../CheeseAndScrewdriver.Web/) and [Aspire AppHost](../../../CheeseAndScrewdriver.AppHost/) are the existing hosts; the domain assembly and adapters are not yet implemented.
- Docs: [ADR-0001](ADR-0001-online-store-technology-stack.md).
- Tests: N/A. This decision does not itself change application behavior.
