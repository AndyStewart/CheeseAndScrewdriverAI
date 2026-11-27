var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddSqlServer("sql")
    .WithDataVolume()
    .AddDatabase("store");

builder.AddDotnetProject("web", "../CheeseAndScrewdriver.Web/CheeseAndScrewdriver.Web.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
