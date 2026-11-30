using System;
using System.ClientModel;
using System.IO;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using OpenAI;

namespace LearnAI.Kernel.Services
{
    public class KernelFactory
    {
        private static readonly HttpClient _tracingHttpClient = new(new PluginTracingHandler())
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        private readonly IConfiguration _configuration;

        public KernelFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Microsoft.SemanticKernel.Kernel CreateKernel()
        {
            var builder = Microsoft.SemanticKernel.Kernel.CreateBuilder();

            string? openAiKey = _configuration["AIGateway:OpenAI:ApiKey"] ?? _configuration["AIProviders:OpenAI:ApiKey"];
            bool hasOpenAiKey = !string.IsNullOrWhiteSpace(openAiKey) &&
                                !openAiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase);

            if (hasOpenAiKey)
            {
                string modelId = _configuration["AIGateway:OpenAI:DefaultModel"]
                    ?? _configuration["AIProviders:OpenAI:ModelId"]
                    ?? "gpt-4o-mini";

                builder.AddOpenAIChatCompletion(modelId, openAiKey!, httpClient: _tracingHttpClient);
                builder.AddOpenAIEmbeddingGenerator("text-embedding-3-small", openAiKey!, httpClient: _tracingHttpClient);
            }
            else
            {
                string ollamaBase = (_configuration["AIGateway:Ollama:Endpoint"] ?? "http://localhost:11434").TrimEnd('/');
                string ollamaModel = _configuration["AIGateway:Ollama:DefaultModel"] ?? "phi3";
                string ollamaEmbedModel = _configuration["AIGateway:Ollama:EmbeddingModel"] ?? "all-minilm";

                var ollamaClient = new OpenAIClient(
                    new ApiKeyCredential("ollama"),
                    new OpenAIClientOptions { Endpoint = new Uri($"{ollamaBase}/v1") });

                builder.AddOpenAIChatCompletion(
                    modelId: ollamaModel,
                    openAIClient: ollamaClient);

                builder.AddOpenAIEmbeddingGenerator(
                    modelId: ollamaEmbedModel,
                    openAIClient: ollamaClient);
            }

            builder.Plugins.AddFromType<TimePlugin>("TimePlugin");
            builder.Plugins.AddFromType<MathPlugin>("MathPlugin");

            string pluginsRoot = Path.Combine(AppContext.BaseDirectory, "Plugins");
            if (Directory.Exists(pluginsRoot))
            {
                foreach (var dir in Directory.GetDirectories(pluginsRoot))
                {
                    if (File.Exists(Path.Combine(dir, "skprompt.txt")))
                    {
                        builder.Plugins.AddFromPromptDirectory(dir, Path.GetFileName(dir));
                    }
                }
            }

            return builder.Build();
        }
    }
}