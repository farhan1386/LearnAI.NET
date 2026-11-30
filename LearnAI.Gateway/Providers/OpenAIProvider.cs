using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;
using System.ClientModel;

namespace LearnAI.Gateway.Providers
{
    public class OpenAIProvider : IAIProvider
    {
        private readonly GatewaySettings _settings;

        public OpenAIProvider(IOptions<GatewaySettings> settings)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public ProviderType ProviderType => ProviderType.OpenAI;

        public IChatClient CreateClient(string? modelName = null)
        {
            string? apiKey = _settings.OpenAI?.ApiKey;
            if (string.IsNullOrWhiteSpace(apiKey) ||
                apiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("OpenAI API key is not configured.");
            }

            string targetModel = !string.IsNullOrWhiteSpace(modelName)
                ? modelName
                : _settings.OpenAI?.DefaultModel
                    ?? throw new InvalidOperationException("OpenAI DefaultModel is not configured.");

            var credential = new ApiKeyCredential(apiKey);
            var chatClient = new OpenAI.Chat.ChatClient(targetModel, credential);

            return chatClient.AsIChatClient();
        }
    }
}