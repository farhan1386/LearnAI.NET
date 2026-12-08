using System.Net.Http.Json;

namespace LearnAI.WebClients
{
    public class BaseClient
    {
        protected readonly HttpClient HttpClient;

        public BaseClient(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        protected async Task<T> GetAsync<T>(string requestUri, CancellationToken cancellationToken = default) where T : new()
        {
            var response = await HttpClient.GetAsync(requestUri, cancellationToken);
            await EnsureSuccessWithBodyAsync(response, cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            return result ?? new T();
        }

        protected async Task<string> GetReturnStringAsync(string requestUri, CancellationToken cancellationToken = default)
        {
            var response = await HttpClient.GetAsync(requestUri, cancellationToken);
            await EnsureSuccessWithBodyAsync(response, cancellationToken);
            return await response.Content.ReadAsStringAsync(cancellationToken) ?? string.Empty;
        }

        protected async Task<TResponse> PostAsync<TRequest, TResponse>(string requestUri, TRequest requestData, CancellationToken cancellationToken = default) where TResponse : new()
        {
            var response = await HttpClient.PostAsJsonAsync(requestUri, requestData, cancellationToken);
            await EnsureSuccessWithBodyAsync(response, cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: cancellationToken);
            return result ?? new TResponse();
        }

        protected async Task<string> PostReturnStringAsync<TRequest>(string requestUri, TRequest requestData, CancellationToken cancellationToken = default)
        {
            var response = await HttpClient.PostAsJsonAsync(requestUri, requestData, cancellationToken);
            await EnsureSuccessWithBodyAsync(response, cancellationToken);
            return await response.Content.ReadAsStringAsync(cancellationToken) ?? string.Empty;
        }

        protected async Task<string> PostMultipartReturnStringAsync(string requestUri, MultipartFormDataContent content, CancellationToken cancellationToken = default)
        {
            var response = await HttpClient.PostAsync(requestUri, content, cancellationToken);
            await EnsureSuccessWithBodyAsync(response, cancellationToken);
            return await response.Content.ReadAsStringAsync(cancellationToken) ?? string.Empty;
        }

        private static async Task EnsureSuccessWithBodyAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.IsSuccessStatusCode) return;

            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(body)
                    ? $"Request failed with status {(int)response.StatusCode} ({response.ReasonPhrase})."
                    : body,
                null,
                response.StatusCode);
        }
    }
}
