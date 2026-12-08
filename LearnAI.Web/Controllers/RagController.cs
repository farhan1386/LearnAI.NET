using LearnAI.WebClients;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class RagController : Controller
    {
        private readonly DynamicClient _dynamicClient;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public RagController(DynamicClient dynamicClient)
        {
            _dynamicClient = dynamicClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPdf(IFormFile file, CancellationToken cancellationToken = default)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(new { success = false, message = "An authenticated user is required." });
            }

            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "A valid PDF file artifact must be selected." });
            }

            try
            {
                using var content = new MultipartFormDataContent();
                using var fileStream = file.OpenReadStream();
                using var streamContent = new StreamContent(fileStream);

                content.Add(streamContent, "file", file.FileName);

                string requestUri = $"rag/upload?userId={Uri.EscapeDataString(userId)}";
                string rawJson = await _dynamicClient.SendPostMultipartReturnStringAsync(requestUri, content, cancellationToken);
                var parsed = JsonSerializer.Deserialize<RagUploadDto>(rawJson, _jsonOptions);

                return Json(new { success = true, message = parsed?.Message ?? "Document uploaded successfully." });
            }
            catch (HttpRequestException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An unexpected error occurred: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Query(string prompt, CancellationToken cancellationToken = default)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(new { success = false, message = "An authenticated user is required." });
            }

            if (string.IsNullOrWhiteSpace(prompt))
            {
                return Json(new { success = false, message = "Prompt cannot be empty." });
            }

            try
            {
                string url = $"rag/query?prompt={Uri.EscapeDataString(prompt)}&userId={Uri.EscapeDataString(userId)}";
                var result = await _dynamicClient.SendGetAsync<RagQueryDto>(url, cancellationToken);
                return Json(new { success = true, response = result?.Response ?? string.Empty });
            }
            catch (HttpRequestException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An unexpected error occurred: {ex.Message}" });
            }
        }

        private class RagUploadDto
        {
            public string? Message { get; set; }
        }

        private class RagQueryDto
        {
            public string? Response { get; set; }
        }
    }
}
