# ADR-0005: Root Primary Ports and DTO Naming

## Status

Accepted

## Date

2026-11-27

## Context

ADR-0004 introduced feature-level `Contracts` namespaces to identify primary ports and DTOs for architecture tests. This added a technical subdivision inside each feature. We want primary entry points to be immediately visible at the domain project root while keeping data shapes alongside the features they describe.

The boundary still needs to prevent entities from escaping through primary-port signatures or nested DTOs. Removing the `Contracts` namespaces must not weaken that protection.

## Decision

We will define primary-port interfaces in the exact root namespace `CheeseAndScrewdriver`, with their source files at the domain project root. Every exported interface in that namespace is a primary port. Feature namespaces will contain application-service implementations, entities, secondary repository ports and DTOs. Repository interfaces will not be identified by a naming exemption; their location outside the root namespace distinguishes them from primary ports.

We will name DTO types with the suffix `Dto`, using normal .NET PascalCase, such as `ProductSummaryDto`, `BasketContentsDto` and `BasketLineDto`. DTOs will remain feature-local rather than use a `Contracts` namespace. Domain enums may be shared across the boundary without a `Dto` suffix.

Primary ports will accept and return DTOs, domain enums and the .NET scalar and transport types explicitly approved in the architecture tests. The tests will inspect asynchronous results, collections and DTO properties and fields recursively. DTO properties will be read-only or init-only, and public fields will be read-only. Services will map entities into detached snapshots; read-only collection interfaces alone do not guarantee deep immutability.

Blazor components will depend on the domain only through root primary-port interfaces, DTOs and enums. Primary ports and DTOs will not depend on entities, service implementations or repository interfaces. Secondary repository ports may exchange entities, and the web host's persistence adapters and composition root may access domain internals.

We will retain the architecture-test project and framework-independent domain checks. ArchUnitNET will identify allowed boundary types by root-interface location, DTO suffix and enum kind rather than a `Contracts` namespace. Reflection-based checks will validate the shapes of all primary-port signatures and exported DTOs. The tests will run as part of `dotnet test CheeseAndScrewdriver.slnx` in the default Debug configuration.

Application services will continue coordinating domain behavior before mapping results. In particular, product browsing will calculate cheese expiry status using the injected clock and the UK business date; the UI will only format the returned values.

## Consequences

Primary entry points are easy to find, DTO roles are visible at use sites, and features no longer need technical `Contracts` subdivisions. No attributes, marker interfaces or additional production assemblies are required.

The root namespace will accumulate interfaces as the application grows, and DTO names become longer. Naming and location are enforced conventions rather than compiler-enforced project boundaries. Moving an interface out of the root namespace changes its architectural role, so consumers and reviews must respect that distinction; the UI dependency checks reject direct access to such feature-level interfaces.

These tests cannot prove correct placement of every business rule or deep immutability of every snapshot. They retain the dependency and entity-leak protections of ADR-0004 while replacing its namespace and repository-name conventions.

## Alternatives considered

We considered retaining feature-level `Contracts` or `Api` namespaces. These allow simple namespace-based tests but retain the technical subdivision we want to remove.

We considered feature-local interfaces and DTOs identified with attributes or marker interfaces. These make roles explicit but add declarations when root location and a suffix are sufficient.

We considered a separate contracts assembly. It would enforce some dependencies through project references but introduces a larger structural change than this application needs.

## Related changes

- Code: [IProductSelection](../../../CheeseAndScrewdriver/IProductSelection.cs), [IBasket](../../../CheeseAndScrewdriver/IBasket.cs), [product DTO](../../../CheeseAndScrewdriver/ProductBrowsing/ProductSummaryDto.cs) and [basket DTO](../../../CheeseAndScrewdriver/Shopping/BasketContentsDto.cs).
- Docs: Supersedes [ADR-0004](ADR-0004-application-port-data-contracts.md) and preserves the ports and adapters structure in [ADR-0002](ADR-0002-ports-and-adapters-architecture.md).
- Tests: [Architecture tests](../../../CheeseAndScrewdriver.ArchitectureTests/ArchitectureTests.cs) and existing [acceptance tests](../../../CheeseAndScrewdriver.AcceptanceTests/).
