using LearnAI.Gateway.Enums;
using LearnAI.Gateway.Factories;
using LearnAI.Gateway.Interfaces;
using LearnAI.Gateway.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace LearnAI.Gateway.Services
{
    public class GatewayService : IGatewayService
    {
        private readonly AIProviderFactory _factory;
        private readonly GatewaySettings _settings;

        public GatewayService(AIProviderFactory factory, IOptions<GatewaySettings>? settings = null)
        {
            _factory = factory;
            _settings = settings?.Value ?? new GatewaySettings();
        }

        public async Task<string> ExecutePromptAsync(GatewayRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                throw new ArgumentException("Prompt cannot be empty.", nameof(request));
            }

            var provider = _factory.GetProvider(request.Provider);
            var client = provider.CreateClient(request.ModelName);

            try
            {
                var response = await client.GetResponseAsync(request.Prompt);
                return response.Text ?? string.Empty;
            }
            finally
            {
                if (client is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }

        public async Task<List<ProviderMetric>> CompareProvidersAsync(string prompt, string? modelName = null)
        {
            var providersToTest = Enum.GetValues<ProviderType>();
            var tasks = providersToTest.Select(providerType => EvaluateSingleProviderAsync(providerType, prompt, modelName));

            var metricsArray = await Task.WhenAll(tasks);
            return metricsArray.ToList();
        }

        private async Task<ProviderMetric> EvaluateSingleProviderAsync(ProviderType providerType, string prompt, string? modelName)
        {
            var metric = new ProviderMetric
            {
                Provider = providerType,
                ModelUsed = ResolveModelDisplayName(providerType, modelName)
            };

            var stopwatch = Stopwatch.StartNew();
            IChatClient? client = null;

            try
            {
                var provider = _factory.GetProvider(providerType);
                client = provider.CreateClient(modelName);

                var response = await client.GetResponseAsync(prompt);

                stopwatch.Stop();
                metric.IsSuccess = true;
                metric.Latency = stopwatch.Elapsed;
                metric.TokenCount = (int)(response.Usage?.TotalTokenCount ?? 0);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                metric.IsSuccess = false;
                metric.Latency = stopwatch.Elapsed;
                metric.ErrorMessage = ex.Message;
            }
            finally
            {
                if (client is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            return metric;
        }

        private string ResolveModelDisplayName(ProviderType providerType, string? modelOverride)
        {
            if (!string.IsNullOrWhiteSpace(modelOverride))
                return modelOverride;

            return providerType switch
            {
                ProviderType.Ollama => _settings.Ollama?.DefaultModel ?? "Default",
                ProviderType.OpenAI => _settings.OpenAI?.DefaultModel ?? "Default",
                ProviderType.AzureOpenAI => _settings.AzureOpenAI?.DefaultDeployment ?? "Default",
                ProviderType.Claude => _settings.Claude?.DefaultModel ?? "Default",
                ProviderType.Gemini => _settings.Gemini?.DefaultModel ?? "Default",
                _ => "Default"
            };
        }
    }
}