# Product browsing acceptance tests

Run with `dotnet test CheeseAndScrewdriver.AcceptanceTests`.

Each scenario hosts the web application and requests the selection anonymously.
Stock is isolated in an in-memory repository, so these tests cover the rendered
page and application port, but not SQL Server or browser-side behavior.
`ShowsExactly` checks the complete product list without requiring a particular order;
`ShowsEmpty` checks the message and the absence of product entries.

Keep `*Tests.cs` files at the project root and journey DSL and helpers under
`Journeys/`. A build-time check enforces the test file naming and placement.
