using LearnAI.Chat.Models;
using LearnAI.WebClients;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class ChatController : Controller
    {
        private readonly DynamicClient _dynamicClient;

        public ChatController(DynamicClient dynamicClient)
        {
            _dynamicClient = dynamicClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task Stream(
            string question,
            string? sessionId,
            string model = "phi4",
            string? systemPrompt = null,
            float temperature = 0.7f,
            int maxTokens = 1000,
            CancellationToken cancellationToken = default)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";

            string url = $"chat/stream?question={Uri.EscapeDataString(question ?? string.Empty)}&model={Uri.EscapeDataString(model ?? string.Empty)}&sessionId={Uri.EscapeDataString(sessionId ?? string.Empty)}&systemPrompt={Uri.EscapeDataString(systemPrompt ?? string.Empty)}&temperature={temperature}&maxTokens={maxTokens}";

            try
            {
                using var response = await _dynamicClient.SendGetStreamAsync(url, cancellationToken);
                response.EnsureSuccessStatusCode();

                using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var reader = new StreamReader(stream);

                while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync(cancellationToken);
                    if (string.IsNullOrEmpty(line)) continue;

                    if (line.StartsWith("data: "))
                    {
                        await Response.WriteAsync($"{line}\n\n", cancellationToken);
                        await Response.Body.FlushAsync(cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                var errorPayload = JsonSerializer.Serialize($"\n\n[Connection Error]: {ex.Message}");
                await Response.WriteAsync($"data: {errorPayload}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }

        [HttpPost]
        [ActionName("Send")]
        public async Task<IActionResult> SendMessage(
            [FromBody] WebChatSendDto? dto,
            CancellationToken cancellationToken = default)
        {
            string userMessage = dto?.UserMessage ?? dto?.Message ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return Json(new
                {
                    success = false,
                    response = "Please enter a valid message."
                });
            }

            try
            {
                string rawModel = dto?.SelectedModel ?? dto?.Model ?? "phi4";
                string model = string.IsNullOrWhiteSpace(rawModel) ? "phi4" : rawModel;
                string sessionId = dto?.SessionId ?? string.Empty;
                string systemPrompt = dto?.SystemPrompt ?? string.Empty;
                float temperature = dto?.Temperature ?? 0.7f;
                int maxTokens = dto?.MaxTokens ?? 1000;

                string url = $"chat?question={Uri.EscapeDataString(userMessage)}&model={Uri.EscapeDataString(model)}&sessionId={Uri.EscapeDataString(sessionId)}&systemPrompt={Uri.EscapeDataString(systemPrompt)}&temperature={temperature}&maxTokens={maxTokens}";

                var apiResult = await _dynamicClient.SendGetAsync<ChatResponse>(url, cancellationToken);

                return Json(new
                {
                    success = true,
                    response = apiResult?.ResponseText ?? string.Empty
                });
            }
            catch (HttpRequestException ex)
            {
                return Json(new
                {
                    success = false,
                    response = $"Failed to reach backend API: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    response = $"An unexpected error occurred: {ex.Message}"
                });
            }
        }
    }
}