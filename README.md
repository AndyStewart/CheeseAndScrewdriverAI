# Cheese and Screwdriver

A server-interactive Blazor store for browsing cheeses and screwdrivers, with Entity Framework Core and SQL Server, orchestrated locally by Aspire.

## Solution structure

`CheeseAndScrewdriver` is the framework-free domain assembly, containing feature-grouped application services, entities and port interfaces. `CheeseAndScrewdriver.Web` provides the Blazor and repository adapters. `CheeseAndScrewdriver.AppHost` orchestrates the web app and SQL Server.

See [ADR-0002](backstage/docs/decisions/ADR-0002-ports-and-adapters-architecture.md) for the dependency boundaries.

## Run locally

Install the .NET 10 SDK and start a Docker-compatible container runtime, then run:

```sh
dotnet run --project CheeseAndScrewdriver.AppHost
```

Open the Aspire dashboard URL printed in the console to access the web app. Aspire starts SQL Server, creates the `store` database and supplies its connection string to the app. On startup the web app applies migrations, including an initial sample selection of cheeses and screwdrivers. SQL Server data is retained in a container volume; Aspire stores the generated database password in the AppHost's user secrets.

SQL Server's Linux container is x64; on an ARM machine it requires x64 emulation, which is not supported by Microsoft for SQL Server containers.

The `StoreDbContext` is registered through `IDbContextFactory<StoreDbContext>` for repository use. Run the acceptance specifications with `dotnet test CheeseAndScrewdriver.AcceptanceTests`.
