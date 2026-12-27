using System.Security.Claims;
using System.Text.Json.Serialization;

using Mediator;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

using Tempo.Accounts.Application.Commands;
using Tempo.Accounts.Contracts;
using Tempo.Accounts.Infrastructure;
using Tempo.Api;
using Tempo.Api.Filters;
using Tempo.Api.OpenApi;
using Tempo.Messaging;
using Tempo.Sessions.Application.Commands;
using Tempo.Sessions.Contracts;
using Tempo.Sessions.Infrastructure;
using Tempo.Settings.Application.Commands;
using Tempo.Settings.Contracts;
using Tempo.Settings.Infrastructure;
using Tempo.Timer.Infrastructure;

const string ApiUserPolicy = "ApiUser";
const string ApiScope = "access_as_user";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AccountFilter>();
    options.Filters.Add<WriteConflictFilter>();
    options.Filters.Add(new ProducesAttribute("application/json"));
}).AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddMediator((MediatorOptions options) =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.Assemblies =
    [
        typeof(ProvisionAccountCommand),
        typeof(ProvisionAccountHandler),
        typeof(ChangeSettingsCommand),
        typeof(ChangeSettingsHandler),
        typeof(PushTagChangesCommand),
        typeof(PushTagChangesHandler),
    ];
    options.PipelineBehaviors = [typeof(UnitOfWorkBehavior<,>)];
});
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<NullableObjectTransformer>());
builder.Services.AddTempoMessaging(builder.Configuration);
builder.Services.AddTimerModule(builder.Configuration);
builder.Services.AddAccountsModule(builder.Configuration);
builder.Services.AddSettingsModule(builder.Configuration);
builder.Services.AddSessionsModule(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        builder.Configuration.Bind("Authentication", options);
        options.MapInboundClaims = false;
    });
builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy(ApiUserPolicy, policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(context =>
            context.User.FindFirstValue("scp")?.Split(' ').Contains(ApiScope) == true));
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapOpenApi();

app.MapControllers().RequireAuthorization(ApiUserPolicy);

app.Run();
