using LearnAI.Gateway.Models;
using LearnAI.WebClients;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class GatewayController : Controller
    {
        private readonly DynamicClient _dynamicClient;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public GatewayController(DynamicClient dynamicClient)
        {
            _dynamicClient = dynamicClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Compare(string prompt, string? modelName = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return Json(new { success = false, message = "Benchmark prompt cannot be empty." });
            }

            try
            {
                string url = $"gateway/compare?prompt={Uri.EscapeDataString(prompt)}";

                if (!string.IsNullOrWhiteSpace(modelName))
                {
                    url += $"&modelName={Uri.EscapeDataString(modelName)}";
                }

                string rawJson = await _dynamicClient.SendGetReturnStringAsync(url, cancellationToken);
                using var doc = JsonDocument.Parse(rawJson);

                return Json(new { success = true, metrics = doc.RootElement.Clone() });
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

        [HttpPost]
        public async Task<IActionResult> Execute([FromBody] GatewayRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return Json(new { success = false, message = "Payload properties configuration is invalid." });
            }

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("gateway/switch", request, cancellationToken);
                var parsedResult = JsonSerializer.Deserialize<GatewayResponseDto>(rawJson, _jsonOptions);

                return Json(new { success = true, data = parsedResult?.Response ?? string.Empty });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private class GatewayResponseDto
        {
            public string Response { get; set; } = string.Empty;
        }
    }
}