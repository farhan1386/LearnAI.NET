using LearnAI.Web.Models;
using LearnAI.WebClients;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class CourseController : Controller
    {
        private readonly DynamicClient _dynamicClient;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public CourseController(DynamicClient dynamicClient, IWebHostEnvironment env, IConfiguration config)
        {
            _dynamicClient = dynamicClient;
            _env = env;
            _config = config;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var totalCounts = new Dictionary<int, int>();
            for (int i = 1; i <= 8; i++)
            {
                totalCounts[i] = 0;
            }

            var relativePath = _config["AppSettings:CurriculumFilePath"] ?? "data/curriculum-data.json";
            var filePath = Path.Combine(_env.WebRootPath, relativePath);

            if (System.IO.File.Exists(filePath))
            {
                var jsonString = await System.IO.File.ReadAllTextAsync(filePath, cancellationToken);
                var rootData = JsonSerializer.Deserialize<Dictionary<string, WeekData>>(jsonString, _jsonOptions);

                if (rootData != null)
                {
                    for (int i = 1; i <= 8; i++)
                    {
                        string key = $"week{i}";
                        if (rootData.TryGetValue(key, out var weekData) && weekData?.Days != null)
                        {
                            int itemCount = 0;
                            foreach (var day in weekData.Days)
                            {
                                if (day.Sections == null) continue;
                                foreach (var sec in day.Sections)
                                {
                                    if (sec.Items == null) continue;
                                    itemCount += sec.Items.Count;
                                }
                            }
                            totalCounts[i] = itemCount;
                        }
                    }
                }
            }

            ViewBag.TotalCounts = JsonSerializer.Serialize(totalCounts);
            return View();
        }

        [Route("Course/Week{id:int}")]
        public async Task<IActionResult> LoadWeek(int id, CancellationToken cancellationToken = default)
        {
            if (id < 1 || id > 8)
                return NotFound();

            string activeKey = $"week{id}";
            string userKey = GetCurrentUserKey();
            WeekData? weekModel = null;

            try
            {
                string apiUrl = $"curriculum/{activeKey}?userId={Uri.EscapeDataString(userKey)}";
                weekModel = await _dynamicClient.SendGetAsync<WeekData>(apiUrl, cancellationToken);
            }
            catch
            {
                var relativePath = _config["AppSettings:CurriculumFilePath"] ?? "data/curriculum-data.json";
                var filePath = Path.Combine(_env.WebRootPath, relativePath);

                if (System.IO.File.Exists(filePath))
                {
                    var jsonString = await System.IO.File.ReadAllTextAsync(filePath, cancellationToken);
                    var rootData = JsonSerializer.Deserialize<Dictionary<string, WeekData>>(jsonString, _jsonOptions);
                    if (rootData != null && rootData.TryGetValue(activeKey, out var fallbackWeek))
                    {
                        weekModel = fallbackWeek;
                    }
                }
            }

            if (weekModel == null)
                return NotFound();

            ViewBag.WeekNumber = id;
            return View("Week", weekModel);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleProgress([FromBody] MvcItemProgressDto? request, CancellationToken cancellationToken = default)
        {
            if (request == null || request.ItemUid == Guid.Empty)
            {
                return Json(new { success = false, message = "A valid ItemUid is required." });
            }

            request.UserId = GetCurrentUserKey();
            request.UserUid = GetCurrentUserUid();

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("curriculum/progress", request, cancellationToken);
                return Content(rawJson, "application/json");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ProgressSummary(CancellationToken cancellationToken = default)
        {
            try
            {
                string userKey = GetCurrentUserKey();
                var summary = await _dynamicClient.SendGetAsync<MvcProgressSummaryDto>($"curriculum/progress/summary?userId={Uri.EscapeDataString(userKey)}", cancellationToken);
                return Json(new { success = true, summary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetProgress([FromBody] MvcResetProgressDto? request, CancellationToken cancellationToken = default)
        {
            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("curriculum/progress/reset", new
                {
                    userId = GetCurrentUserKey(),
                    weekKey = request?.WeekKey
                }, cancellationToken);

                return Content(rawJson, "application/json");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetCurrentUserKey()
        {
            return User.FindFirstValue(ClaimTypes.Email)
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? "default-user";
        }

        private Guid? GetCurrentUserUid()
        {
            var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(rawId, out var uid) ? uid : null;
        }
    }

    public class MvcItemProgressDto
    {
        public string? UserId { get; set; }
        public Guid? UserUid { get; set; }
        public Guid ItemUid { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class MvcResetProgressDto
    {
        public string? WeekKey { get; set; }
    }

    public class MvcProgressSummaryDto
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Percentage { get; set; }
        public Dictionary<string, MvcWeekProgressDto>? Weeks { get; set; }
    }

    public class MvcWeekProgressDto
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Percentage { get; set; }
    }
}
