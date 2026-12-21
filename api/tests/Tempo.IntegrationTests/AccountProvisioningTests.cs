using System.Net;

using Microsoft.Data.SqlClient;

namespace Tempo.IntegrationTests;

[Collection(ApiCollection.Name)]
public class AccountProvisioningTests(ApiFixture fixture)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    [Fact]
    public Task A_request_creates_Adas_account_from_her_token() => AssertAccountCreatedAsync(ApiFixture.Ada);

    [Fact]
    public Task A_request_creates_Graces_account_from_her_token() => AssertAccountCreatedAsync(ApiFixture.Grace);

    [Fact]
    public async Task Concurrent_first_requests_create_one_account_and_one_event()
    {
        using var client = await fixture.CreateClientAsync(ApiFixture.Katherine);

        var responses = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(_ => client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken)));

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
        Assert.Equal(1, await CountAsync("accounts.Accounts", "Id", ApiFixture.Katherine));
        Assert.Equal(1, await CountAsync("accounts.OutboxMessages", "AccountId", ApiFixture.Katherine));
    }

    [Fact]
    public async Task A_new_account_gets_its_default_tags_thread_and_settings()
    {
        using var client = await fixture.CreateClientAsync(ApiFixture.Grace);
        (await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken)).EnsureSuccessStatusCode();

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(Timeout);
        while ((await CountAsync("sessions.Tags", "AccountId", ApiFixture.Grace),
                   await CountAsync("sessions.Threads", "AccountId", ApiFixture.Grace),
                   await CountAsync("settings.AccountSettings", "AccountId", ApiFixture.Grace)) != (3, 1, 1))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500), timeout.Token);
        }
    }

    private async Task AssertAccountCreatedAsync(TestUser user)
    {
        using var client = await fixture.CreateClientAsync(user);

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand(
            "SELECT COUNT(*), MAX(Email), MAX(DisplayName) FROM accounts.Accounts WHERE Id = @id", connection);
        command.Parameters.AddWithValue("@id", user.Id);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        await reader.ReadAsync(TestContext.Current.CancellationToken);
        Assert.Equal((1, user.Email, user.Name), (reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
    }

    private async Task<int> CountAsync(string table, string accountColumn, TestUser user)
    {
        await using var connection = await OpenAsync();
        await using var command = new SqlCommand($"SELECT COUNT(*) FROM {table} WHERE {accountColumn} = @id", connection);
        command.Parameters.AddWithValue("@id", user.Id);

        return Convert.ToInt32(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }

    private async Task<SqlConnection> OpenAsync()
    {
        var connection = new SqlConnection(fixture.DatabaseConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        return connection;
    }
}
