using CustomCodeFramework.Cqrs.Dispatching;
using Dhole.AI.Api.Endpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Dhole.AI.IntegrationTests;

[TestClass]
public sealed class AiGranularCatalogReadScopeTests
{
    [TestMethod]
    public async Task CatalogReadsUseDistinctPolicies()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization();
        builder.Services.AddScoped<IQueryDispatcher>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<ICommandDispatcher>(_ => throw new InvalidOperationException("Metadata only"));
        await using var app = builder.Build();
        app.MapAiConnectionEndpoints();
        app.MapAiModelEndpoints();
        app.MapAiProfileEndpoints();
        app.MapAiPromptTemplateEndpoints();
        var routes = ((IEndpointRouteBuilder)app).DataSources.SelectMany(x => x.Endpoints).OfType<RouteEndpoint>()
            .Where(x => x.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Contains("GET")).ToArray();
        var expected = new (string Path, string Scope)[] {
            ("/api/ai/connections", "dhole.ai.connections.view"),
            ("/api/ai/connections/{connectionId:guid}", "dhole.ai.connections.view-detail"),
            ("/api/ai/models", "dhole.ai.models.view"),
            ("/api/ai/models/{modelId:guid}", "dhole.ai.models.view-detail"),
            ("/api/ai/profiles", "dhole.ai.profiles.view"),
            ("/api/ai/profiles/{profileId:guid}", "dhole.ai.profiles.view-detail"),
            ("/api/ai/profiles/by-key/{key}", "dhole.ai.profiles.view-by-key"),
            ("/api/ai/prompt-templates", "dhole.ai.prompt-templates.view"),
            ("/api/ai/prompt-templates/{promptTemplateId:guid}", "dhole.ai.prompt-templates.view-detail"),
        };
        Assert.AreEqual(expected.Length, routes.Length);
        foreach (var item in expected)
        {
            var route = routes.Single(r => "/" + r.RoutePattern.RawText!.Trim('/') == item.Path);
            CollectionAssert.AreEquivalent(new[] { "Scope:" + item.Scope }, route.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(x => x.Policy).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray());
            Assert.IsNull(route.Metadata.GetMetadata<IAllowAnonymous>());
        }
    }
}
