// Local orchestration: starts PostgreSQL in Docker and the API, wires the connection string,
// and opens the Aspire dashboard (logs, traces, metrics). Later deployed to Azure with azd.
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()  // data survives restarts
    .WithPgAdmin();    // web UI to browse the database

// Database name = connection string name read by the API ("ConnectionStrings:BlindSpend").
var database = postgres.AddDatabase("BlindSpend");

builder.AddProject<Projects.BlindSpend_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
