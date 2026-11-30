using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;

namespace LearnAI.Gateway.Providers
{
    public class OllamaProvider : IAIProvider
    {
        private readonly GatewaySettings _settings;

        public OllamaProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public ProviderType ProviderType => ProviderType.Ollama;

        public IChatClient CreateClient(string? modelName = null)
        {
            string endpoint = _settings.Ollama?.Endpoint
                ?? throw new InvalidOperationException("Ollama Endpoint is not configured.");

            string targetModel = !string.IsNullOrWhiteSpace(modelName)
                ? modelName
                : _settings.Ollama?.DefaultModel
                    ?? throw new InvalidOperationException("Ollama DefaultModel is not configured.");

            return new OllamaChatClient(new Uri(endpoint), targetModel);
        }
    }
}