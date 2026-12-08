using LearnAI.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public HomeController(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var relativePath = _config["AppSettings:CurriculumFilePath"] ?? "data/curriculum-data.json";
            var filePath = Path.Combine(_env.WebRootPath, relativePath);
            var totalCounts = new Dictionary<int, int>();

            for (int i = 1; i <= 8; i++)
            {
                totalCounts[i] = 0;
            }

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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}