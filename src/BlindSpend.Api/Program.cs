using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Sync;
using BlindSpend.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry, health checks, service discovery and resilience (BlindSpend.ServiceDefaults).
builder.AddServiceDefaults();

builder.Services.AddInfrastructure(builder.Configuration);
// Use cases (Application layer).
builder.Services.AddScoped<SyncService>();
builder.Services.AddScoped<CategorisationService>();
builder.Services.AddScoped<CategoryCorrectionService>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await app.Services.MigrateDatabaseAsync(app.Configuration);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapDefaultEndpoints(); // /health and /alive, development only

app.Run();
