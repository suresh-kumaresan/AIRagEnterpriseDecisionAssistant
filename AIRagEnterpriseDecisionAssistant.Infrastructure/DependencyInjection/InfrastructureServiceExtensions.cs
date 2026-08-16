using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Ollama;
using AIRagEnterpriseDecisionAssistant.Infrastructure.Documents;
using AIRagEnterpriseDecisionAssistant.Infrastructure.Persistence;
using AIRagEnterpriseDecisionAssistant.Infrastructure.VectorStore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Qdrant.Client;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ---------------------------------------------------------
        // Configuration
        // ---------------------------------------------------------

        services.Configure<OllamaOptions>(
            configuration.GetSection("Ollama"));

        services.Configure<QdrantOptions>(
            configuration.GetSection("Qdrant"));

        // ---------------------------------------------------------
        // AI Services
        // ---------------------------------------------------------

        services.AddHttpClient<IChatService, OllamaChatService>(
            (serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<OllamaOptions>>()
                    .Value;

                client.BaseAddress = new Uri(options.BaseUrl);

                // Ollama local LLM generation can take longer
                // than the default HttpClient timeout.
                client.Timeout = TimeSpan.FromMinutes(5);
            });

        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(
            (serviceProvider, client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<OllamaOptions>>()
                    .Value;

                client.BaseAddress = new Uri(options.BaseUrl);
            });

        // ---------------------------------------------------------
        // Document Processing
        // ---------------------------------------------------------

        services.AddSingleton<IDocumentTextExtractor,
            PdfTextExtractor>();

        services.AddSingleton<DocumentChunker>();

        services.AddSingleton<IDocumentChunker,
            DocumentChunker>();

        // ---------------------------------------------------------
        // Document Repository
        // ---------------------------------------------------------

        services.AddSingleton<IDocumentRepository,
            InMemoryDocumentRepository>();

        // ---------------------------------------------------------
        // Qdrant Client
        // ---------------------------------------------------------

        services.AddSingleton<QdrantClient>(serviceProvider =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<QdrantOptions>>()
                .Value;

            return new QdrantClient(
                host: options.Host,
                port: options.Port,
                https: options.Https,
                apiKey: options.ApiKey);
        });

        // ---------------------------------------------------------
        // Vector Store
        // ---------------------------------------------------------

        services.AddSingleton<IVectorStore,
            QdrantVectorStore>();

        return services;
    }
}