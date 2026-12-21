using System.Security.Claims;

using Microsoft.AspNetCore.Authentication.JwtBearer;

using Tempo.Accounts.Infrastructure;
using Tempo.Messaging;
using Tempo.Sessions.Infrastructure;
using Tempo.Settings.Infrastructure;
using Tempo.Timer.Infrastructure;

const string ApiUserPolicy = "ApiUser";
const string ApiScope = "access_as_user";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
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

var api = app.MapGroup("/api/v1")
    .RequireAuthorization(ApiUserPolicy)
    .AddEndpointFilter(AccountEndpointFilter.InvokeAsync);
api.MapGet("/me", (ClaimsPrincipal user) => new Me(
    user.FindFirstValue("oid")!,
    user.FindFirstValue("name"),
    user.FindFirstValue("email")));

app.Run();

internal sealed record Me(string Id, string? Name, string? Email);
