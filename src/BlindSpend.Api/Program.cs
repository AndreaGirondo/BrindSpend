using BlindSpend.Application.Assistant;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Privacy;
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
builder.Services.AddScoped<BudgetFunctions>();
builder.Services.AddScoped<AssistantService>();

// Privacy: PrivacyFilter is the only gateway to the AI model; it logs every send.
builder.Services.AddScoped<TransparencyLogger>();
builder.Services.AddScoped<PrivacyFilter>();
builder.Services.AddScoped<IAiCategorySuggester>(sp => sp.GetRequiredService<PrivacyFilter>());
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
