using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tempo.IntegrationTests;

[Collection(ApiCollection.Name)]
public class SettingsEndpointTests(ApiFixture fixture)
{
    private const string Path = "/api/v1/settings";

    private static readonly Settings Defaults = new(25, 5, 30, 4, false, false, "bell", 70, "chime", 70, "system", 0);

    [Fact]
    public async Task A_new_account_gets_the_default_settings()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());

        Assert.Equal(Defaults, await GetAsync(client));
    }

    [Fact]
    public async Task Changed_settings_are_returned_and_kept()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var changed = new Settings(50, 10, 20, 3, true, true, "digital", 10, "none", 20, "dark", 1_000);

        var response = await client.PutAsJsonAsync(Path, changed, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(changed, await response.Content.ReadFromJsonAsync<Settings>(TestContext.Current.CancellationToken));
        Assert.Equal(changed, await GetAsync(client));
    }

    [Fact]
    public async Task Settings_left_out_of_a_change_stay_unchanged()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());

        await client.PutAsJsonAsync(Path, new { updatedAt = 1_000, sessionMinutes = 50 }, TestContext.Current.CancellationToken);
        await client.PutAsJsonAsync(Path, new { updatedAt = 2_000, appearance = "dark" }, TestContext.Current.CancellationToken);

        Assert.Equal(Defaults with { SessionMinutes = 50, Appearance = "dark", UpdatedAt = 2_000 }, await GetAsync(client));
    }

    [Fact]
    public async Task A_change_older_than_the_last_one_returns_the_newer_settings()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        await client.PutAsJsonAsync(Path, new { updatedAt = 2_000, sessionMinutes = 50 }, TestContext.Current.CancellationToken);

        var response = await client.PutAsJsonAsync(
            Path, new { updatedAt = 1_000, sessionMinutes = 15 }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            Defaults with { SessionMinutes = 50, UpdatedAt = 2_000 },
            await response.Content.ReadFromJsonAsync<Settings>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task An_invalid_setting_is_refused_with_its_error_code()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());

        var response = await client.PutAsJsonAsync(
            Path, new { updatedAt = 1_000, sessionMinutes = 91 }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal("settings.phaseDuration", problem.GetProperty("code").GetString());
        Assert.Equal(Defaults, await GetAsync(client));
    }

    [Fact]
    public async Task Settings_belong_to_the_account_that_changed_them()
    {
        using var one = await fixture.CreateClientAsync(fixture.NewUser());
        using var another = await fixture.CreateClientAsync(fixture.NewUser());

        await one.PutAsJsonAsync(Path, new { updatedAt = 1_000, sessionMinutes = 50 }, TestContext.Current.CancellationToken);

        Assert.Equal(Defaults, await GetAsync(another));

        await another.PutAsJsonAsync(Path, new { updatedAt = 2_000, sessionMinutes = 15 }, TestContext.Current.CancellationToken);

        Assert.Equal(50, (await GetAsync(one)).SessionMinutes);
    }

    private static async Task<Settings> GetAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<Settings>(Path, TestContext.Current.CancellationToken))!;

    private sealed record Settings(
        int SessionMinutes,
        int ShortBreakMinutes,
        int LongBreakMinutes,
        int CycleLength,
        bool AutoStartBreaks,
        bool AutoStartSessions,
        string SessionCompleteSound,
        int SessionCompleteVolume,
        string BreakCompleteSound,
        int BreakCompleteVolume,
        string Appearance,
        long UpdatedAt);
}
