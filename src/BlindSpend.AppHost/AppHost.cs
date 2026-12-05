// Local orchestration: starts PostgreSQL and Ollama in Docker, then the API and the React app,
// wires the connection strings, and opens the Aspire dashboard (logs, traces, metrics).
// Later deployed to Azure with azd.
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()  // data survives restarts
    .WithPgAdmin();    // web UI to browse the database

// Database name = connection string name read by the API ("ConnectionStrings:BlindSpend").
var database = postgres.AddDatabase("BlindSpend");

// Local AI model. The first start downloads it (about 2 GB); the volume keeps it afterwards.
var ollama = builder.AddOllama("ollama")
    .WithDataVolume();
var chatModel = ollama.AddModel("chat", "llama3.2"); // "ConnectionStrings:chat"

// The API does not wait for the model: until it is ready, AI features answer "unavailable".
var api = builder.AddProject<Projects.BlindSpend_Api>("api")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(chatModel);

// React app (Vite dev server). npm install runs first; the API address reaches vite.config.ts
// as services__api__https__0, used by its /api proxy.
builder.AddViteApp("web", "../BlindSpend.Web")
    .WithNpm()
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();
