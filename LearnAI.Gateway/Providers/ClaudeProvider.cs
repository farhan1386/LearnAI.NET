using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;
using System.ClientModel;

namespace LearnAI.Gateway.Providers
{
    public class ClaudeProvider : IAIProvider
    {
        private readonly GatewaySettings _settings;

        public ClaudeProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public ProviderType ProviderType => ProviderType.Claude;

        public IChatClient CreateClient(string? modelName = null)
        {
            string? apiKey = _settings.Claude?.ApiKey;
            if (string.IsNullOrWhiteSpace(apiKey) ||
                apiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Claude API key is not configured.");
            }

            string targetModel = !string.IsNullOrWhiteSpace(modelName)
                ? modelName
                : _settings.Claude?.DefaultModel ?? throw new InvalidOperationException("Claude DefaultModel is not configured.");

            var credential = new ApiKeyCredential(apiKey);
            var options = new OpenAI.OpenAIClientOptions { Endpoint = new Uri("https://anthropic.com") };

            var client = new OpenAI.Chat.ChatClient(targetModel, credential, options);
            return client.AsIChatClient();
        }
    }
}
