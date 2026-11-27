# ADR-0003: Acceptance Testing

## Status

Accepted

## Date

2026-11-27

## Context

The store's functionality needs to be specified in terms that customers can understand and verified against agreed scenarios. Automated acceptance tests can provide fast feedback on completed work, including functionality generated with AI, and reduce the need to check every scenario manually.

Tests that exercise the entire application can provide useful evidence, but they may be slower than tests that exercise an appropriate application boundary directly. No single test level can confirm every kind of behavior.

## Decision

We will specify and verify functionality with automated acceptance tests expressed in a code-based internal domain-specific language (DSL). Scenarios will describe behavior in customer-understandable terms, using the language of the domain. We will not use Cucumber for these specifications.

For each scenario, we will choose the fastest entry point that can meaningfully verify the behavior and risks being tested. This may be a primary port in the domain assembly, or the browser using Playwright when the behavior requires it. Other boundaries may be used where appropriate.

We will use these tests to provide high confidence and rapid feedback, not a guarantee of complete correctness. A test at one boundary does not by itself verify behavior outside that boundary; scenarios involving the user interface or infrastructure require evidence at a boundary that exercises those concerns.

## Consequences

Customer-readable scenarios can connect agreed behavior to executable checks and help confirm whether completed work, including AI-generated work, meets expectations. Choosing an appropriate entry point can keep feedback fast.

The team must design and maintain the internal DSL and keep it understandable to customers. Faster tests may miss defects in boundaries they do not exercise, while browser-level tests can be slower and require more setup. Acceptance tests reduce manual verification but do not eliminate the need for other checks or judgment.

The choice of test framework and the detailed DSL design remain open. No acceptance-test infrastructure is introduced by this decision.

## Alternatives considered

Cucumber was considered as a way to express acceptance scenarios. We will use an internal code-based DSL instead because the team prefers working directly in code.

## Related changes

- Code: The [domain assembly](../../../CheeseAndScrewdriver/) and [web host](../../../CheeseAndScrewdriver.Web/) provide potential test boundaries; this decision does not change them.
- Docs: [ADR-0002](ADR-0002-ports-and-adapters-architecture.md) describes the ports and adapters architecture.
- Tests: N/A. No acceptance tests or test infrastructure have been added yet.
