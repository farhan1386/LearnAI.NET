using System;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace LearnAI.Azure.Services
{
    public class AzureOpenAIProvider
    {
        private readonly GatewaySettings _settings;

        public AzureOpenAIProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public IChatClient CreateClient(string? deploymentName = null)
        {
            string? endpoint = _settings.AzureOpenAI?.Endpoint;
            if (string.IsNullOrWhiteSpace(endpoint) ||
                endpoint.Equals("https://azure.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Azure OpenAI endpoint is not configured.");
            }

            string targetDeployment = !string.IsNullOrWhiteSpace(deploymentName)
                ? deploymentName
                : _settings.AzureOpenAI?.DefaultDeployment
                    ?? throw new InvalidOperationException("Azure OpenAI DefaultDeployment is not configured.");

            string? apiKey = _settings.AzureOpenAI?.ApiKey;
            AzureOpenAIClient azureClient = !string.IsNullOrWhiteSpace(apiKey)
                ? new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey))
                : new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential());

            return azureClient.GetChatClient(targetDeployment).AsIChatClient();
        }
    }
}