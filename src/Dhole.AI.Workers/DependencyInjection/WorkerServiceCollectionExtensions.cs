using CustomCodeFramework.Messaging.DependencyInjection;
using CustomCodeFramework.Messaging.Outbox.DependencyInjection;
using CustomCodeFramework.Redis.Streams.DependencyInjection;
using CustomCodeFramework.Workers.DependencyInjection;
using Dhole.AI.Infrastructure.DependencyInjection;
using Dhole.AI.Worker.Health;
using Dhole.AI.Worker.EmailAnalysis;
using Dhole.AI.Worker.Outbox;
using Dhole.AI.Worker.Streams;
using Dhole.AI.Worker.Workers;

namespace Dhole.AI.Worker.DependencyInjection;

public static class WorkerServiceCollectionExtensions
{
    public static IServiceCollection AddAiWorker(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddAiWorkerInfrastructure(configuration);
        services.AddCustomCodeRedisStreams(configuration);
        services
            .AddHttpClient<
                IDataExtractionAiEmailRequestClient,
                DataExtractionAiEmailRequestClient
            >(client => client.Timeout = Timeout.InfiniteTimeSpan)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddHttpClient(
            DataExtractionInternalEndpointHealthCheck.HttpClientName,
            client =>
                client.Timeout = TimeSpan.FromSeconds(
                    ReadPositiveInt(
                        configuration[
                            "Monitoring:AsyncEmail:InternalEndpointTimeoutSeconds"
                        ],
                        5
                    )
                )
        ).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

        services.AddAiMessaging(configuration);
        services.AddAiStreamHandlers();
        services
            .AddHealthChecks()
            .AddCheck<AiEmailJobsHealthCheck>("ai-email-jobs")
            .AddCheck<DataExtractionInternalEndpointHealthCheck>(
                "data-extraction-internal-endpoint"
            );
        services.AddAiPeriodicWorkers(configuration);

        return services;
    }

    private static int ReadPositiveInt(string? value, int fallback)
    {
        return int.TryParse(value, out var parsed) && parsed > 0
            ? parsed
            : fallback;
    }

    private static IServiceCollection AddAiMessaging(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddCustomCodeMessaging(configuration);
        services.AddCustomCodeMessagingOutbox(configuration);

        services.AddCustomCodeOutboxProcessor<OutboxProcessor>();
        services.AddCustomCodeInboxProcessor<InboxProcessor>();

        services.AddCustomCodeMessagingOutboxHostedServices();
        services.AddCustomCodeRedisStreamConsumerBackgroundService();

        return services;
    }

    private static IServiceCollection AddAiStreamHandlers(this IServiceCollection services)
    {
        services.AddCustomCodeRedisStreamHandler<AiConnectionCreatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiConnectionUpdatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiConnectionDeletedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiConnectionActivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiConnectionInactivatedStreamHandler>();

        services.AddCustomCodeRedisStreamHandler<AiModelCreatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiModelUpdatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiModelDeletedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiModelActivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiModelInactivatedStreamHandler>();

        services.AddCustomCodeRedisStreamHandler<AiProfileCreatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiProfileUpdatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiProfileDeletedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiProfileActivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiProfileInactivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiProfileModelsChangedStreamHandler>();

        services.AddCustomCodeRedisStreamHandler<AiPromptTemplateCreatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiPromptTemplateUpdatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiPromptTemplateDeletedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiPromptTemplateActivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiPromptTemplateInactivatedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<AiPricingEmailAnalysisRequestedStreamHandler>();

        // Execution lifecycle events are emitted back into dhole.ai.events for observability.
        // The AI worker intentionally does not react to them, but it still has to handle them
        // so the Redis consumer can ACK the entries instead of accumulating them in the PEL.
        services.AddCustomCodeRedisStreamHandler<IgnoreAiExecutionStartedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<IgnoreAiExecutionCompletedStreamHandler>();
        services.AddCustomCodeRedisStreamHandler<IgnoreAiExecutionFailedStreamHandler>();

        return services;
    }

    private static IServiceCollection AddAiPeriodicWorkers(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddCustomCodeWorkers(configuration);

        // AiEmailAnalysisWorker owns scoped persistence/orchestrator dependencies.
        // Register it as a scoped implementation and let the dispatcher create one
        // isolated scope per parallel slot.
        services.AddScoped<AiEmailAnalysisWorker>();

        services.AddCustomCodePeriodicWorker<AiCacheWarmupWorker>();
        services.AddCustomCodePeriodicWorker<AiConnectionHealthWorker>();
        services.AddCustomCodePeriodicWorker<AiExecutionCleanupWorker>();
        services.AddCustomCodePeriodicWorker<AiEmailAnalysisOrphanRecoveryWorker>();
        services.AddCustomCodePeriodicWorker<AiEmailAnalysisDispatcherWorker>();

        return services;
    }
}
