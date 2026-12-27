using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.Data.SqlClient;

namespace Tempo.IntegrationTests;

[Collection(ApiCollection.Name)]
public class TagsEndpointTests(ApiFixture fixture)
{
    private const string Path = "/api/v1/tags/changes";

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    [Fact]
    public async Task A_new_account_gets_the_default_tags()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());

        var changes = await PullDefaultsAsync(client);

        Assert.Equal(
            [("Work", "#1E88E5", 0), ("Personal", "#43A047", 1), ("Study", "#FB8C00", 2)],
            changes.Tags.OrderBy(tag => tag.Order).Select(tag => (tag.Title, tag.Color, tag.Order)));
        Assert.All(changes.Tags, tag => Assert.Equal((null, 0, false), (tag.Preset, tag.UpdatedAt, tag.Deleted)));
    }

    [Fact]
    public async Task A_pull_returns_only_what_changed_since_the_cursor()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var cursor = (await PullDefaultsAsync(client)).Cursor;
        var reading = NewTag() with { Preset = new Preset(50, 10, 20, 3, true, false) };

        await PushAsync(client, reading);

        var changes = await PullAsync(client, cursor);
        Assert.Equal([reading], changes.Tags);
        Assert.Empty((await PullAsync(client, changes.Cursor)).Tags);
    }

    [Fact]
    public async Task An_edited_tag_replaces_the_old_one_and_can_lose_its_preset()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var cursor = (await PullDefaultsAsync(client)).Cursor;
        var reading = NewTag() with { Preset = new Preset(50, 10, 20, 3, true, false) };
        await PushAsync(client, reading);
        var writing = reading with { Title = "Writing", Preset = null, UpdatedAt = 2_000 };

        await PushAsync(client, writing);

        Assert.Equal([writing], (await PullAsync(client, cursor)).Tags);
    }

    [Fact]
    public async Task A_deleted_tag_comes_back_as_a_tombstone()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var work = (await PullDefaultsAsync(client)).Tags.Single(tag => tag.Title == "Work");

        await PushAsync(client, work with { Deleted = true, UpdatedAt = 1_000 });

        var pulled = (await PullAsync(client, null)).Tags;
        Assert.Equal(3, pulled.Count);
        Assert.True(pulled.Single(tag => tag.Id == work.Id).Deleted);
    }

    [Fact]
    public async Task An_older_edit_loses_to_a_newer_one()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var cursor = (await PullDefaultsAsync(client)).Cursor;
        var newer = NewTag() with { UpdatedAt = 2_000 };
        await PushAsync(client, newer);

        await PushAsync(client, newer with { Title = "Old", UpdatedAt = 1_000 });

        Assert.Equal([newer], (await PullAsync(client, cursor)).Tags);
    }

    [Fact]
    public async Task One_invalid_tag_refuses_the_whole_batch()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());
        var cursor = (await PullDefaultsAsync(client)).Cursor;

        var response = await PostAsync(client, NewTag(), NewTag() with { Color = "blue" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
        Assert.Equal("sessions.tagColor", problem.GetProperty("code").GetString());
        Assert.Empty((await PullAsync(client, cursor)).Tags);
    }

    [Fact]
    public async Task An_unknown_cursor_is_refused()
    {
        using var client = await fixture.CreateClientAsync(fixture.NewUser());

        var response = await client.GetAsync($"{Path}?since=yesterday", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task A_pull_does_not_return_another_accounts_tags()
    {
        using var one = await fixture.CreateClientAsync(fixture.NewUser());
        using var another = await fixture.CreateClientAsync(fixture.NewUser());
        var reading = NewTag();
        await PushAsync(one, reading);

        var others = (await PullDefaultsAsync(another)).Tags;

        Assert.DoesNotContain(others, tag => tag.Id == reading.Id);
    }

    [Fact]
    public async Task A_push_cannot_change_another_accounts_tag()
    {
        using var one = await fixture.CreateClientAsync(fixture.NewUser());
        using var another = await fixture.CreateClientAsync(fixture.NewUser());
        var reading = NewTag();
        await PushAsync(one, reading);

        var response = await PostAsync(another, reading with { Title = "Taken over", UpdatedAt = 9_000 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(reading, (await PullAsync(one, null)).Tags);
    }

    [Fact]
    public async Task A_change_that_commits_late_is_not_skipped()
    {
        var user = fixture.NewUser();
        using var client = await fixture.CreateClientAsync(user);
        var defaults = await PullDefaultsAsync(client);
        var work = defaults.Tags.Single(tag => tag.Title == "Work");
        var reading = NewTag();

        await using var connection = new SqlConnection(fixture.DatabaseConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(TestContext.Current.CancellationToken);
        await using (var insert = new SqlCommand(
            """
            INSERT INTO sessions.Tags (Id, AccountId, Title, Color, [Order], IsDeleted, UpdatedAt)
            VALUES (@id, @account, @title, @color, 9, 0, 1000)
            """,
            connection,
            transaction))
        {
            insert.Parameters.AddWithValue("@id", reading.Id);
            insert.Parameters.AddWithValue("@account", user.Id);
            insert.Parameters.AddWithValue("@title", reading.Title);
            insert.Parameters.AddWithValue("@color", reading.Color);
            await insert.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        await PushAsync(client, work with { Title = "Job", UpdatedAt = 1_000 });
        var during = await PullAsync(client, defaults.Cursor);
        await transaction.CommitAsync(TestContext.Current.CancellationToken);
        var after = await PullAsync(client, during.Cursor);

        Assert.DoesNotContain(during.Tags, tag => tag.Id == reading.Id);
        Assert.Contains(after.Tags, tag => tag.Id == reading.Id);
    }

    private static Tag NewTag() => new(Guid.NewGuid(), "Reading", "#ABCDEF", 3, null, 1_000, false);

    private static async Task PushAsync(HttpClient client, params Tag[] tags) =>
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, tags)).StatusCode);

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, params Tag[] tags) =>
        client.PostAsJsonAsync(Path, new { tags }, TestContext.Current.CancellationToken);

    private static async Task<Changes> PullAsync(HttpClient client, string? since) =>
        (await client.GetFromJsonAsync<Changes>(
            since is null ? Path : $"{Path}?since={since}", TestContext.Current.CancellationToken))!;

    private static async Task<Changes> PullDefaultsAsync(HttpClient client)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(Timeout);
        while (true)
        {
            var changes = await PullAsync(client, null);
            if (changes.Tags.Count(tag => tag.UpdatedAt == 0) == 3)
            {
                return changes;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250), timeout.Token);
        }
    }

    private sealed record Changes(string Cursor, IReadOnlyList<Tag> Tags);

    private sealed record Tag(Guid Id, string Title, string Color, int Order, Preset? Preset, long UpdatedAt, bool Deleted);

    private sealed record Preset(
        int SessionMinutes, int ShortBreakMinutes, int LongBreakMinutes, int CycleLength, bool AutoStartBreaks, bool AutoStartSessions);
}
