using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;

namespace TaskFlow.Api.Documentation;

public static class OpenApiConfiguration
{
    public static void AddTaskFlowOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "TaskFlow API";
                document.Info.Description = "Zadania, filtry i kontrola dostępu. JWT do lokalnych ćwiczeń.";
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Wklej sam token z lokalnego pliku .local/tokens.json."
                };
                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, _) =>
            {
                var metadata = context.Description.ActionDescriptor.EndpointMetadata;
                if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
                {
                    operation.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                        }
                    ];
                }

                if (operation.Responses is not null)
                {
                    if (operation.Responses.TryGetValue("401", out var unauthorized))
                        unauthorized.Description = "Brak tokenu JWT, token niepoprawny lub wygasły.";
                    if (operation.Responses.TryGetValue("403", out var forbidden))
                        forbidden.Description = "Token jest poprawny, ale brakuje roli lub wymaganego claim.";
                }
                return Task.CompletedTask;
            });
        });
    }
}
