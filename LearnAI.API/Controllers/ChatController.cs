using LearnAI.Chat.Models;
using LearnAI.Chat.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly ConversationMemoryService _memoryService;
        private readonly TokenService _tokenService;

        public ChatController(
            ChatService chatService,
            ConversationMemoryService memoryService,
            TokenService tokenService)
        {
            _chatService = chatService;
            _memoryService = memoryService;
            _tokenService = tokenService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string question,
            [FromQuery] string? sessionId,
            [FromQuery] string model = "phi4",
            [FromQuery] string? systemPrompt = null,
            [FromQuery] float temperature = 0.7f,
            [FromQuery] int maxTokens = 1000,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("The 'question' query parameter is required.");
            }

            var request = new ChatRequest
            {
                Message = question,
                AIModel = model,
                SessionId = sessionId,
                SystemPrompt = systemPrompt,
                Temperature = temperature,
                MaximumTokens = maxTokens
            };

            var result = await _chatService.AskAsync(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result.ErrorMessage);
            }

            return Ok(result);
        }

        [HttpGet("stream")]
        public async Task Stream(
            [FromQuery] string question,
            [FromQuery] string? sessionId,
            [FromQuery] string model = "phi4",
            [FromQuery] string? systemPrompt = null,
            [FromQuery] float temperature = 0.7f,
            [FromQuery] int maxTokens = 1000,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                Response.StatusCode = 400;
                await Response.WriteAsync("The 'question' query parameter is required.", cancellationToken);
                return;
            }

            Response.ContentType = "text/event-stream";
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            var request = new ChatRequest
            {
                Message = question,
                AIModel = model,
                SessionId = sessionId,
                SystemPrompt = systemPrompt,
                Temperature = temperature,
                MaximumTokens = maxTokens
            };

            try
            {
                await foreach (var chunk in _chatService.StreamAsync(request, cancellationToken).WithCancellation(cancellationToken))
                {
                    var serializedChunk = JsonSerializer.Serialize(chunk);
                    await Response.WriteAsync($"data: {serializedChunk}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                var errorChunk = JsonSerializer.Serialize($"\n\n[Stream Error]: {ex.Message}");
                await Response.WriteAsync($"data: {errorChunk}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }

        [HttpDelete("session/{sessionId}")]
        public IActionResult ClearSession(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return BadRequest("Session ID is required.");
            }

            bool removed = _memoryService.ClearSession(sessionId);
            return Ok(new { Cleared = removed, SessionId = sessionId });
        }

        [HttpPost("analyze")]
        public IActionResult AnalyzeTokens([FromBody] string text)
        {
            return Ok(_tokenService.Analyze(text));
        }
    }
}