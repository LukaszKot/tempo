using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tempo.Api.OpenApi;

internal sealed class NullableObjectTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        foreach (var schema in document.Components?.Schemas?.Values.OfType<OpenApiSchema>() ?? [])
        {
            foreach (var (name, property) in schema.Properties?.ToList() ?? [])
            {
                if (property.OneOf is [{ Type: JsonSchemaType.Null }, var nullable])
                {
                    schema.Properties![name] = nullable;
                    schema.Required?.Remove(name);
                }
            }
        }

        return Task.CompletedTask;
    }
}
