using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Mscc.GenerativeAI.Microsoft;
using System;

namespace LearnAI.Gateway.Providers
{
    public class GeminiProvider : IAIProvider
    {
        private readonly GatewaySettings _settings;

        public GeminiProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public ProviderType ProviderType => ProviderType.Gemini;

        public IChatClient CreateClient(string? modelName = null)
        {
            string? apiKey = _settings.Gemini?.ApiKey;
            if (string.IsNullOrWhiteSpace(apiKey) ||
                apiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Gemini API key is not configured.");
            }

            string targetModel = !string.IsNullOrWhiteSpace(modelName)
                ? modelName
                : _settings.Gemini?.DefaultModel
                    ?? throw new InvalidOperationException("Gemini DefaultModel is not configured.");

            return new GeminiChatClient(apiKey: apiKey, model: targetModel);
        }
    }
}
