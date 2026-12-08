using System.Text.Json;

namespace LearnAI.WebClients
{
    public class DynamicClient : BaseClient
    {
        public DynamicClient(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<TResponse> SendPostAsync<TRequest, TResponse>(string requestUri, TRequest requestData, CancellationToken cancellationToken = default) where TResponse : new()
        {
            return await PostAsync<TRequest, TResponse>(requestUri, requestData, cancellationToken);
        }

        public async Task<string> SendPostReturnStringAsync<TRequest>(string requestUri, TRequest requestData, CancellationToken cancellationToken = default)
        {
            return await PostReturnStringAsync(requestUri, requestData, cancellationToken);
        }

        public async Task<string> SendPostMultipartReturnStringAsync(string requestUri, MultipartFormDataContent content, CancellationToken cancellationToken = default)
        {
            return await PostMultipartReturnStringAsync(requestUri, content, cancellationToken);
        }

        public async Task<T> SendGetAsync<T>(string requestUri, CancellationToken cancellationToken = default) where T : new()
        {
            return await GetAsync<T>(requestUri, cancellationToken);
        }

        public async Task<string> SendGetReturnStringAsync(string requestUri, CancellationToken cancellationToken = default)
        {
            return await GetReturnStringAsync(requestUri, cancellationToken);
        }

        public async Task<HttpResponseMessage> SendGetStreamAsync(string requestUri, CancellationToken cancellationToken = default)
        {
            return await HttpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }

        public async Task<JsonElement> ExecuteMcpAsync(string serverName, string toolName, object? arguments, CancellationToken cancellationToken = default)
        {
            string uri = $"mcp/tools/execute?serverName={Uri.EscapeDataString(serverName)}&toolName={Uri.EscapeDataString(toolName)}";
            return await PostAsync<object, JsonElement>(uri, arguments ?? new { }, cancellationToken);
        }
    }
}
