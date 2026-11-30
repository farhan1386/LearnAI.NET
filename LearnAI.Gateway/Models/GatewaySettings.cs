namespace LearnAI.Gateway.Models
{
    public class GatewaySettings
    {
        public OpenAISettings? OpenAI { get; set; }
        public AzureOpenAISettings? AzureOpenAI { get; set; }
        public ClaudeSettings? Claude { get; set; }
        public GeminiSettings? Gemini { get; set; }
        public OllamaSettings? Ollama { get; set; }
    }

    public class OpenAISettings
    {
        public string? ApiKey { get; set; }
        public string? DefaultModel { get; set; }
    }

    public class AzureOpenAISettings
    {
        public string? ApiKey { get; set; }
        public string? Endpoint { get; set; }
        public string? DefaultDeployment { get; set; }
    }

    public class ClaudeSettings
    {
        public string? ApiKey { get; set; }
        public string? DefaultModel { get; set; }
    }

    public class GeminiSettings
    {
        public string? ApiKey { get; set; }
        public string? DefaultModel { get; set; }
    }

    public class OllamaSettings
    {
        public string? Endpoint { get; set; }
        public string? DefaultModel { get; set; }
    }
}