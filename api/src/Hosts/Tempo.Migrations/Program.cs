using Microsoft.Extensions.Hosting;

using Tempo.Migrations;
using Tempo.Timer.Infrastructure;

// Runs as the caj-tempo-migrate Container Apps Job, which CI starts before
// each API rollout (ADR-0002, ADR-0003). An exception exits non-zero, which
// fails the execution and stops the rollout.
var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTimerModule(builder.Configuration);

using var host = builder.Build();

await DatabaseMigrator.MigrateAsync(host.Services);
