using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;

namespace LearnAI.Gateway.Providers
{
    public class AzureOpenAIProvider : IAIProvider
    {
        private readonly GatewaySettings _settings;

        public AzureOpenAIProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public ProviderType ProviderType => ProviderType.AzureOpenAI;

        public IChatClient CreateClient(string? modelName = null)
        {
            string? endpoint = _settings.AzureOpenAI?.Endpoint;
            if (string.IsNullOrWhiteSpace(endpoint) ||
                endpoint.Equals("https://azure.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Azure OpenAI endpoint is not configured.");
            }

            string deploymentName = !string.IsNullOrWhiteSpace(modelName)
                ? modelName
                : _settings.AzureOpenAI?.DefaultDeployment
                    ?? throw new InvalidOperationException("Azure OpenAI DefaultDeployment is not configured.");

            string? apiKey = _settings.AzureOpenAI?.ApiKey;
            AzureOpenAIClient azureClient = !string.IsNullOrWhiteSpace(apiKey)
                ? new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey))
                : new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential());

            return azureClient.GetChatClient(deploymentName).AsIChatClient();
        }
    }
}
