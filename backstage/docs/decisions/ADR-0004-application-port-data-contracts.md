# ADR-0004: Application Port Data Contracts

## Status

Superseded by ADR-0005

## Date

2026-11-27

## Context

ADR-0002 places application services, entities and port interfaces in the same domain assembly. This keeps dependencies pointing inward, but does not prevent primary ports from returning entities to the user interface.

Product browsing returned mutable product entities. The Blazor page inspected entity subtypes and invoked cheese expiry rules itself. This coupled the primary adapter to domain internals and placed responsibility for obtaining the business date in the UI. Basket operations already returned record-shaped snapshots.

Documented conventions alone do not reliably prevent these dependencies from being introduced, including during AI-assisted changes.

## Decision

We will define primary-port interfaces and their DTOs in a `Contracts` namespace within each feature in the domain assembly. Exported domain interfaces are primary ports unless their names end in `Repository`, which identifies secondary repository ports.

Primary ports will accept and return DTOs, contract enums and explicitly approved .NET scalar and transport types. This restriction applies recursively through asynchronous results, collections and DTO properties and fields. DTO properties will be read-only or init-only, and public fields will be read-only. Services will return detached snapshots rather than entities. Read-only collection interfaces do not guarantee deep immutability; services remain responsible for not exposing mutable internal storage.

Application services will coordinate domain behavior and map entities to DTOs before returning. Domain entities will retain business rules. For product browsing, the application service will obtain the current UK business date from an injected `TimeProvider` and return the expiry status calculated by the cheese entity. The UI will format values and choose display labels without inspecting entities or invoking their behavior.

Blazor components will depend on the domain only through feature contracts. Repository ports may continue to exchange entities. Persistence adapters and the composition root in the web host may access domain internals to implement and wire the ports. We will not introduce a contracts assembly or move persistence adapters as part of this decision.

We will enforce these boundaries with a dedicated xUnit architecture-test project included in the solution. ArchUnitNET will check contract and component dependencies. Reflection-based checks will validate primary-port signatures and nested DTO shapes, and project/reference checks will protect the framework-independent domain required by ADR-0002. Build-time analyzers inherited from the repository build configuration are not runtime domain dependencies.

The tests will run with `dotnet test CheeseAndScrewdriver.slnx` in the default Debug configuration. They will discover ports and contract types by convention rather than list individual services. Any expansion of the approved transport types must preserve the boundary and update its tests.

## Consequences

UI components no longer receive tracked or mutable domain entities, and domain changes do not automatically become presentation contracts. Architecture violations produce actionable test failures alongside functional regressions.

DTOs and mapping add code. Namespace conventions and the transport-type allowlist require maintenance. These tests are build-time feedback rather than compiler or editor diagnostics, and they cannot prove that every business rule belongs in the correct layer or that every snapshot is deeply immutable.

This decision refines ADR-0002 without changing its dependency direction, feature grouping or location of persistence adapters.

## Alternatives considered

We considered documenting the rule without automated checks. This adds little tooling but leaves enforcement dependent on reviews.

We considered a Roslyn analyzer. It could provide immediate editor and build feedback, but requires more custom tooling than architecture tests at this scale.

We considered a separate contracts assembly. It could enforce contract dependencies through project references, but adds project boundaries and does not by itself stop the web host accessing entities needed by its persistence adapters.

We considered allowing entities through primary ports and mapping in the UI. This retains the coupling and permits business decisions to spread into adapters.

## Related changes

- Code: [Product browsing](../../../CheeseAndScrewdriver/ProductBrowsing/), [product selection service](../../../CheeseAndScrewdriver/ProductBrowsing/ProductSelection.cs), [shopping](../../../CheeseAndScrewdriver/Shopping/) and [Blazor product page](../../../CheeseAndScrewdriver.Web/Components/Pages/Home.razor). ADR-0005 relocates the primary ports and DTOs.
- Docs: [ADR-0002](ADR-0002-ports-and-adapters-architecture.md), [ADR-0005](ADR-0005-root-primary-ports-and-dto-naming.md) and [decision index](index.md).
- Tests: [Architecture tests](../../../CheeseAndScrewdriver.ArchitectureTests/ArchitectureTests.cs) and existing [cheese expiry acceptance tests](../../../CheeseAndScrewdriver.AcceptanceTests/CheeseExpiryTests.cs).
