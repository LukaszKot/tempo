using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

using DotNet.Testcontainers.Builders;

namespace Tempo.IntegrationTests;

[Collection(ApiCollection.Name)]
public class OpenApiDocumentTests(ApiFixture fixture)
{
    [Fact]
    public async Task Get_openapi_document_returns_an_openapi_document()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.True(document.RootElement.TryGetProperty("openapi", out _));
    }

    [Fact]
    public async Task The_iphone_app_client_is_generated_from_the_served_document()
    {
        using var client = fixture.CreateClient();
        var committedPath = Path.Combine(
            CommonDirectoryPath.GetGitDirectory().DirectoryPath, "ios", "TempoKit", "Sources", "TempoAPI", "openapi.json");

        var served = await client.GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        var committed = await File.ReadAllTextAsync(committedPath, TestContext.Current.CancellationToken);

        Assert.Equal(WithoutServers(committed), WithoutServers(served));
    }

    private static string WithoutServers(string json)
    {
        var document = JsonNode.Parse(json)!.AsObject();
        document.Remove("servers");

        return document.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }
}
