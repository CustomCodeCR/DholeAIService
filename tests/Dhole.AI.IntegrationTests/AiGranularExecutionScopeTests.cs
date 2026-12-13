using CustomCodeFramework.Cqrs.Dispatching;
using CustomCodeFramework.Mongo.Abstractions;
using Dhole.AI.Api.Endpoints;
using Dhole.AI.Api.Services;
using Dhole.AI.Persistence.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Dhole.AI.IntegrationTests;

[TestClass]
public sealed class AiGranularExecutionScopeTests
{
    [TestMethod]
    public async Task ActiveRoutesHaveExactlyOneIndependentPolicy()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization();
        builder.Services.AddHttpClient();
        builder.Services.AddScoped<IQueryDispatcher>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<ICommandDispatcher>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<AiFileChatService>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<ServiceDbContext>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<IConnectionMultiplexer>(_ => throw new InvalidOperationException("Metadata only"));
        builder.Services.AddScoped<IMongoContext>(_ => throw new InvalidOperationException("Metadata only"));
        await using var app = builder.Build();
        app.MapAiExecutionEndpoints();
        app.MapAiFileExecutionEndpoints();
        app.MapAiOperationsEndpoints();
        app.MapAiQueueBrowserEndpoints();
        app.MapAiLogisticsV2Endpoints();
        app.MapAiLogisticsNewsEndpoints();
        var routes = ((IEndpointRouteBuilder)app).DataSources.SelectMany(x => x.Endpoints).OfType<RouteEndpoint>().ToArray();
        var expected = new (string Method, string Path, string Scope)[] {
            ("GET", "/api/ai/executions", "dhole.ai.executions.view"),
            ("GET", "/api/ai/executions/{executionId:guid}", "dhole.ai.executions.view-detail"),
            ("POST", "/api/ai/executions/chat", "dhole.ai.executions.chat"),
            ("POST", "/api/ai/executions/structured", "dhole.ai.executions.structured"),
            ("POST", "/api/ai/executions/embeddings", "dhole.ai.executions.embeddings"),
            ("POST", "/api/ai/executions/{executionId:guid}/cancel", "dhole.ai.executions.cancel"),
            ("POST", "/api/ai/executions/chat-file", "dhole.ai.executions.chat-file"),
            ("GET", "/api/ai/operations/state", "dhole.ai.operations.view-state"),
            ("POST", "/api/ai/operations/jobs/{jobId:guid}/cancel", "dhole.ai.jobs.cancel"),
            ("POST", "/api/ai/operations/jobs/{jobId:guid}/retry", "dhole.ai.jobs.retry"),
            ("POST", "/api/ai/operations/redis/pending/clear", "dhole.ai.redis.clear-pending"),
            ("POST", "/api/ai/operations/redis/trim", "dhole.ai.redis.trim"),
            ("POST", "/api/ai/operations/mongo/execution-snapshots/purge", "dhole.ai.mongo.purge-execution-snapshots"),
            ("POST", "/api/ai/operations/ollama/models/{modelId:guid}/unload", "dhole.ai.ollama.unload-model"),
            ("GET", "/api/ai/operations/jobs/search", "dhole.ai.jobs.search"),
            ("POST", "/api/ai/logistics/nearest-ports", "dhole.ai.logistics.nearest-ports"),
            ("POST", "/api/ai/logistics/news/analyze", "dhole.ai.logistics.analyze-news"),
        };
        Assert.AreEqual(expected.Length, routes.Length);
        foreach (var item in expected)
        {
            var route = routes.Single(r => "/" + r.RoutePattern.RawText!.Trim('/') == item.Path &&
                r.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Contains(item.Method));
            CollectionAssert.AreEquivalent(new[] { "Scope:" + item.Scope }, route.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(x => x.Policy).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray());
            Assert.IsNull(route.Metadata.GetMetadata<IAllowAnonymous>());
        }
    }
}
