using LearnAI.WebClients;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class KernelController : Controller
    {
        private readonly DynamicClient _dynamicClient;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public KernelController(DynamicClient dynamicClient)
        {
            _dynamicClient = dynamicClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ExecutePlan([FromBody] KernelGoalDto? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Goal))
            {
                return Json(new { success = false, message = "Goal is required." });
            }

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("kernel/plan", request);
                var parsed = JsonSerializer.Deserialize<KernelOutputDto>(rawJson, _jsonOptions);
                return Json(new { success = true, output = parsed?.Output });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RunWorkflow([FromBody] KernelWorkflowDto? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Input))
            {
                return Json(new { success = false, message = "Workflow input is required." });
            }

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("kernel/workflow", request);
                var parsed = JsonSerializer.Deserialize<KernelOutputDto>(rawJson, _jsonOptions);
                return Json(new { success = true, output = parsed?.Output });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveMemory([FromBody] KernelMemorySaveDto? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Content))
            {
                return Json(new { success = false, message = "Memory content is required." });
            }

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("kernel/memory", request);
                var parsed = JsonSerializer.Deserialize<KernelMessageDto>(rawJson, _jsonOptions);
                return Json(new { success = true, message = parsed?.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchMemory(string query, int maxResults = 3)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new { success = false, message = "Query is required." });
            }

            try
            {
                string url = $"kernel/memory/search?query={Uri.EscapeDataString(query)}&maxResults={maxResults}";
                var results = await _dynamicClient.SendGetAsync<List<object>>(url);
                return Json(new { success = true, results });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Plugins()
        {
            try
            {
                var plugins = await _dynamicClient.SendGetAsync<List<object>>("kernel/plugins");
                return Json(new { success = true, plugins });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class KernelGoalDto
    {
        public string? Goal { get; set; }
    }

    public class KernelWorkflowDto
    {
        public string? Input { get; set; }
        public string? InitialState { get; set; }
    }

    public class KernelMemorySaveDto
    {
        public string? Content { get; set; }
        public string? Description { get; set; }
    }

    public class KernelOutputDto
    {
        public string? Output { get; set; }
    }

    public class KernelMessageDto
    {
        public string? Message { get; set; }
    }
}