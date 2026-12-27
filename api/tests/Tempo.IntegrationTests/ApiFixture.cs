using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;

using Microsoft.Data.SqlClient;

using Testcontainers.MsSql;
using Testcontainers.ServiceBus;

namespace Tempo.IntegrationTests;

public sealed class ApiFixture : IAsyncLifetime
{
    public const string Audience = "api://tempo-test";
    public const string AllowedOrigin = "https://web.example.test";

    public static readonly TestUser Ada = new(Guid.Parse("00000000-0000-0000-0000-0000000000a1"), "Ada Lovelace", "ada@example.test");
    public static readonly TestUser Grace = new(Guid.Parse("00000000-0000-0000-0000-0000000000b2"), "Grace Hopper", "grace@example.test");
    public static readonly TestUser Katherine = new(Guid.Parse("00000000-0000-0000-0000-0000000000c3"), "Katherine Johnson", "katherine@example.test");

    private const string Database = "tempo";
    private const string IssuerAlias = "issuer";
    private const string SqlServerAlias = "sql";
    private const string ServiceBusAlias = "servicebus";
    private const int IssuerPort = 8080;
    private const int ApiPort = 8080;

    private static readonly TestUser[] NewUsers = [.. Enumerable.Range(1, 50)
        .Select(number => new TestUser(Guid.NewGuid(), $"User {number}", $"user{number}@example.test"))];
    private static readonly TestUser[] Users = [Ada, Grace, Katherine, .. NewUsers];

    private readonly ConcurrentQueue<TestUser> _newUsers = new(NewUsers);

    private readonly INetwork _network;
    private readonly IContainer _issuer;
    private readonly MsSqlContainer _sqlServer;
    private readonly ServiceBusContainer _serviceBus;
    private readonly IFutureDockerImage _apiImage;
    private readonly IFutureDockerImage _migrationsImage;
    private IContainer? _api;

    public ApiFixture()
    {
        _network = new NetworkBuilder().Build();
        _issuer = new ContainerBuilder("ghcr.io/navikt/mock-oauth2-server:8.0.1")
            .WithNetwork(_network)
            .WithNetworkAliases(IssuerAlias)
            .WithPortBinding(IssuerPort, true)
            .WithEnvironment("JSON_CONFIG", IssuerConfig())
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r =>
                r.ForPort(IssuerPort).ForPath("/default/.well-known/openid-configuration")))
            .Build();
        _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithNetwork(_network)
            .WithNetworkAliases(SqlServerAlias)
            .Build();
        _serviceBus = new ServiceBusBuilder("mcr.microsoft.com/azure-messaging/servicebus-emulator:2.0.1")
            .WithAcceptLicenseAgreement(true)
            .WithConfig(Path.Combine(AppContext.BaseDirectory, "servicebus-config.json"))
            .WithMsSqlContainer(_network, _sqlServer, SqlServerAlias, MsSqlBuilder.DefaultPassword)
            .WithNetworkAliases(ServiceBusAlias)
            .Build();
        _apiImage = new ImageFromDockerfileBuilder()
            .WithDockerfileDirectory(CommonDirectoryPath.GetGitDirectory(), "api")
            .WithDockerfile("src/Hosts/Tempo.Api/Dockerfile")
            .Build();
        _migrationsImage = new ImageFromDockerfileBuilder()
            .WithDockerfileDirectory(CommonDirectoryPath.GetGitDirectory(), "api")
            .WithDockerfile("src/Hosts/Tempo.Migrations/Dockerfile")
            .Build();
    }

    public string ServiceBusConnectionString => _serviceBus.GetConnectionString();

    public string DatabaseConnectionString =>
        new SqlConnectionStringBuilder(_sqlServer.GetConnectionString()) { InitialCatalog = Database }.ConnectionString;

    public TestUser NewUser() =>
        _newUsers.TryDequeue(out var user) ? user : throw new InvalidOperationException("Every new test user is taken.");

    public HttpClient CreateClient() =>
        new() { BaseAddress = new Uri($"http://{_api!.Hostname}:{_api.GetMappedPublicPort(ApiPort)}") };

    public async Task<HttpClient> CreateClientAsync(TestUser user)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await TokenAsync(user.Scope));

        return client;
    }

    public Task<string> ValidTokenAsync() => TokenAsync(Ada.Scope);

    public Task<string> TokenWithoutScopeAsync() => TokenAsync(TokenKind.WithoutScope);

    public Task<string> TokenForAnotherAudienceAsync() => TokenAsync(TokenKind.AnotherAudience);

    public async Task<string> ApiLogsAsync()
    {
        var (stdout, _) = await _api!.GetLogsAsync(ct: TestContext.Current.CancellationToken);

        return stdout;
    }

    public async ValueTask InitializeAsync()
    {
        await _network.CreateAsync();
        await Task.WhenAll(_issuer.StartAsync(), _serviceBus.StartAsync(), _apiImage.CreateAsync(), _migrationsImage.CreateAsync());
        await MigrateAsync();

        _api = new ContainerBuilder(_apiImage)
            .WithNetwork(_network)
            .WithPortBinding(ApiPort, true)
            .WithEnvironment("Authentication__Authority", $"http://{IssuerAlias}:{IssuerPort}/default")
            .WithEnvironment("Authentication__Audience", Audience)
            .WithEnvironment("Authentication__RequireHttpsMetadata", "false")
            .WithEnvironment("Cors__AllowedOrigins__0", AllowedOrigin)
            .WithEnvironment("ConnectionStrings__Tempo", NetworkConnectionString())
            .WithEnvironment(
                "ServiceBus__ConnectionString",
                $"Endpoint=sb://{ServiceBusAlias};SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;")
            .WithEnvironment("ServiceBus__QueueName", ServiceBusFixture.QueueName)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r =>
                r.ForPort(ApiPort).ForPath("/health")))
            .Build();
        await _api.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_api is not null)
        {
            await _api.DisposeAsync();
        }

        await _issuer.DisposeAsync();
        await _serviceBus.DisposeAsync();
        await _sqlServer.DisposeAsync();
        await _apiImage.DisposeAsync();
        await _migrationsImage.DisposeAsync();
        await _network.DisposeAsync();
    }

    private async Task MigrateAsync()
    {
        await using (var connection = new SqlConnection(_sqlServer.GetConnectionString()))
        {
            await connection.OpenAsync();
            await using var command = new SqlCommand(
                $"CREATE DATABASE [{Database}]; ALTER DATABASE [{Database}] SET READ_COMMITTED_SNAPSHOT ON;", connection);
            await command.ExecuteNonQueryAsync();
        }

        await using var migrations = new ContainerBuilder(_migrationsImage)
            .WithNetwork(_network)
            .WithEnvironment("ConnectionStrings__Tempo", NetworkConnectionString())
            .Build();
        await migrations.StartAsync();
        if (await migrations.GetExitCodeAsync() != 0)
        {
            var (stdout, stderr) = await migrations.GetLogsAsync();
            throw new InvalidOperationException($"The migrations image failed.\n{stdout}\n{stderr}");
        }
    }

    private string NetworkConnectionString() =>
        new SqlConnectionStringBuilder(_sqlServer.GetConnectionString())
        {
            DataSource = $"{SqlServerAlias},{MsSqlBuilder.MsSqlPort}",
            InitialCatalog = Database,
        }.ConnectionString;

    private async Task<string> TokenAsync(string kind)
    {
        using var http = new HttpClient();
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"http://{_issuer.Hostname}:{_issuer.GetMappedPublicPort(IssuerPort)}/default/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["client_id"] = "tempo-integration-tests",
                ["client_secret"] = "test-secret",
                ["scope"] = kind,
            }),
        };
        request.Headers.Host = $"{IssuerAlias}:{IssuerPort}";

        using var response = await http.SendAsync(request, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(TestContext.Current.CancellationToken);

        return token!.AccessToken;
    }

    private static string IssuerConfig()
    {
        static object Mapping(string kind, TestUser user, string audience, string? scope)
        {
            var claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(),
                ["oid"] = user.Id.ToString(),
                ["name"] = user.Name,
                ["email"] = user.Email,
                ["aud"] = new[] { audience },
            };
            if (scope is not null)
            {
                claims["scp"] = scope;
            }

            return new { requestParam = "scope", match = kind, claims };
        }

        return JsonSerializer.Serialize(new
        {
            interactiveLogin = false,
            tokenCallbacks = new[]
            {
                new
                {
                    issuerId = "default",
                    tokenExpiry = 3600,
                    requestMappings = Users
                        .Select(user => Mapping(user.Scope, user, Audience, "access_as_user"))
                        .Append(Mapping(TokenKind.WithoutScope, Ada, Audience, null))
                        .Append(Mapping(TokenKind.AnotherAudience, Ada, "api://another-app", "access_as_user"))
                        .ToArray(),
                },
            },
        });
    }

    private static class TokenKind
    {
        public const string WithoutScope = "without-scope";
        public const string AnotherAudience = "another-audience";
    }

    private sealed record TokenResponse([property: JsonPropertyName("access_token")] string AccessToken);
}

public sealed record TestUser(Guid Id, string Name, string Email)
{
    public string Scope => $"user-{Id}";
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFixture>
{
    public const string Name = "Api";
}
