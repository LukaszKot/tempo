using Tempo.Timer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddTimerModule(builder.Configuration);

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapOpenApi();

app.Run();
