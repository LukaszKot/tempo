using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Tempo.Api.Tests;

public class MeEndpointTests(AuthenticatedApiFixture fixture) : IClassFixture<AuthenticatedApiFixture>
{
    [Fact]
    public async Task Without_a_token_returns_401()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task With_a_token_for_another_audience_returns_401()
    {
        var response = await GetMeAsync(await fixture.TokenForAnotherAudienceAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Without_the_access_as_user_scope_returns_403()
    {
        var response = await GetMeAsync(await fixture.TokenWithoutScopeAsync());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Returns_the_signed_in_user()
    {
        var response = await GetMeAsync(await fixture.ValidTokenAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<Me>(TestContext.Current.CancellationToken);
        Assert.Equal(AuthenticatedApiFixture.UserId, me!.Id);
        Assert.Equal(AuthenticatedApiFixture.UserName, me.Name);
        Assert.Equal(AuthenticatedApiFixture.UserEmail, me.Email);
    }

    [Fact]
    public async Task Allows_the_web_app_origin()
    {
        using var client = fixture.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/me");
        request.Headers.Add("Origin", AuthenticatedApiFixture.AllowedOrigin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        request.Headers.Add("Access-Control-Request-Headers", "authorization");

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(
            AuthenticatedApiFixture.AllowedOrigin,
            Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Health_stays_anonymous()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<HttpResponseMessage> GetMeAsync(string token)
    {
        using var client = fixture.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);
    }

    private sealed record Me(string Id, string Name, string Email);
}
