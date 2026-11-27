# Cheese browsing acceptance tests

Run with `dotnet test CheeseAndScrewdriver.AcceptanceTests`.

These are executable specifications, not yet connected to the application. The
journey drivers deliberately throw until the cheese feature provides the
necessary setup and browsing boundaries; the tests are expected to fail.

When connecting them, stock setup must isolate each scenario, the visitor must
be unsigned in, and selection assertions must inspect what the visitor sees.
`ShowsExactly` must check the complete list without requiring a particular
order. `ShowsEmpty` must check the message and the absence of cheese entries.
