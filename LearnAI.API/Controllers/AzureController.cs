using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AzureController : ControllerBase
    {
        private readonly IChatClient _chatClient;

        public AzureController(IChatClient chatClient)
        {
            _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
        }

        [HttpPost("chat")]
        public async Task<IActionResult> ProcessChat(
            [FromBody] AzureChatRequestDto? request,
            CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Prompt parameter is required.");
            }

            try
            {
                var messages = BuildMessages(request);
                ChatResponse response = await _chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);
                return Ok(new { text = response.Text });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(499);
            }
            catch (OperationCanceledException ex)
            {
                return StatusCode(403, new { error = "Security Block", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Infrastructure Failure", details = ex.Message });
            }
        }

        [HttpPost("stream")]
        public async IAsyncEnumerable<string> ProcessStream(
            [FromBody] AzureChatRequestDto? request,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                yield break;
            }

            var messages = BuildMessages(request);

            await foreach (var update in _chatClient.GetStreamingResponseAsync(messages, cancellationToken: cancellationToken))
            {
                if (!string.IsNullOrEmpty(update.Text))
                {
                    yield return update.Text;
                }
            }
        }

        private static List<ChatMessage> BuildMessages(AzureChatRequestDto request)
        {
            var messages = new List<ChatMessage>();

            if (!string.IsNullOrWhiteSpace(request.SystemMessage))
            {
                messages.Add(new ChatMessage(ChatRole.System, request.SystemMessage));
            }

            messages.Add(new ChatMessage(ChatRole.User, request.Prompt));
            return messages;
        }
    }

    public class AzureChatRequestDto
    {
        public string Prompt { get; set; } = string.Empty;
        public string? SystemMessage { get; set; }
    }
}
