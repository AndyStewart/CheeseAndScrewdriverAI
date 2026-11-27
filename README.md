# Cheese and Screwdriver

An empty server-interactive Blazor application with Entity Framework Core and SQL Server, orchestrated locally by Aspire.

## Run locally

Install the .NET 10 SDK and start a Docker-compatible container runtime, then run:

```sh
dotnet run --project CheeseAndScrewdriver.AppHost
```

Open the Aspire dashboard URL printed in the console to access the web app. Aspire starts SQL Server, creates the empty `store` database and supplies its connection string to the app. SQL Server data is retained in a container volume; Aspire stores the generated database password in the AppHost's user secrets.

SQL Server's Linux container is x64; on an ARM machine it requires x64 emulation, which is not supported by Microsoft for SQL Server containers.

The empty `StoreDbContext` is registered through `IDbContextFactory<StoreDbContext>` for use in Blazor components. No entities or migrations are included.
