using System.Net.Http.Json;

namespace Tempo.IntegrationTests;

[Collection(ApiCollection.Name)]
public class CrossAccountEndpointTests(ApiFixture fixture)
{
    [Fact]
    public async Task Me_returns_the_callers_own_account()
    {
        using var ada = await fixture.CreateClientAsync(ApiFixture.Ada);
        using var grace = await fixture.CreateClientAsync(ApiFixture.Grace);

        var adaMe = await ada.GetFromJsonAsync<Me>("/api/v1/me", TestContext.Current.CancellationToken);
        var graceMe = await grace.GetFromJsonAsync<Me>("/api/v1/me", TestContext.Current.CancellationToken);

        Assert.Equal(ApiFixture.Ada.Id.ToString(), adaMe!.Id);
        Assert.Equal(ApiFixture.Grace.Id.ToString(), graceMe!.Id);
    }

    private sealed record Me(string Id);
}
