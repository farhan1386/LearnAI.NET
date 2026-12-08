using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using LearnAI.Azure.Services;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;

namespace LearnAI.Azure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAzureInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<GatewaySettings>(configuration.GetSection("AIGateway"));

            services.AddSingleton<IChatClient>(sp =>
            {
                var gatewaySection = configuration.GetSection("AIGateway");
                var azureSection = gatewaySection.GetSection("AzureOpenAI");

                var endpoint = azureSection["Endpoint"];
                var fallbackEndpoint = azureSection["FallbackEndpoint"];
                var safetyEndpoint = gatewaySection["AzureContentSafety:Endpoint"];

                var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
                var watchLogger = loggerFactory.CreateLogger<AzureAIMonitor>();
                var routeLogger = loggerFactory.CreateLogger<FailoverService>();

                var settingsOptions = sp.GetRequiredService<IOptions<GatewaySettings>>();
                var defaultModel = settingsOptions.Value.AzureOpenAI?.DefaultDeployment ?? "gpt-4o";

                IChatClient primaryClient;
                IChatClient fallbackClient;

                bool isPlaceholderEndpoint = string.IsNullOrWhiteSpace(endpoint) ||
                                             endpoint.Equals("https://azure.com", StringComparison.OrdinalIgnoreCase);

                if (isPlaceholderEndpoint)
                {
                    var ollamaEndpoint = gatewaySection["Ollama:Endpoint"] ?? "http://localhost:11434";
                    var ollamaModel = gatewaySection["Ollama:DefaultModel"] ?? "phi3";

                    primaryClient = new OllamaChatClient(new Uri(ollamaEndpoint), ollamaModel);
                    fallbackClient = new OllamaChatClient(new Uri(ollamaEndpoint), ollamaModel);
                }
                else
                {
                    var baseProvider = new AzureOpenAIProvider(settingsOptions);
                    primaryClient = baseProvider.CreateClient();

                    var fallbackTargetUri = new Uri(
                        !string.IsNullOrWhiteSpace(fallbackEndpoint) &&
                        !fallbackEndpoint.Equals("https://azure-fallback.com", StringComparison.OrdinalIgnoreCase)
                            ? fallbackEndpoint
                            : endpoint!);

                    string? apiKey = settingsOptions.Value.AzureOpenAI?.ApiKey;
                    AzureOpenAIClient fallbackAzureClient = !string.IsNullOrWhiteSpace(apiKey)
                        ? new AzureOpenAIClient(fallbackTargetUri, new AzureKeyCredential(apiKey))
                        : new AzureOpenAIClient(fallbackTargetUri, new DefaultAzureCredential());

                    fallbackClient = fallbackAzureClient.GetChatClient(defaultModel).AsIChatClient();
                }

                bool isPlaceholderSafety = string.IsNullOrWhiteSpace(safetyEndpoint) ||
                                           safetyEndpoint.Equals("https://azure.com", StringComparison.OrdinalIgnoreCase);

                var activeSafetyUri = isPlaceholderSafety ? "https://localhost" : safetyEndpoint!;

                return primaryClient
                    .AsBuilder()
                    .Use(inner => new ContentService(inner, activeSafetyUri))
                    .Use(inner => new FailoverService(inner, fallbackClient, routeLogger))
                    .Use(inner => new AzureAIMonitor(inner, watchLogger))
                    .Build();
            });

            return services;
        }
    }
}