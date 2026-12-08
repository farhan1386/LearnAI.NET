using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurriculumController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LearnAIDbContext _dbContext;

        public CurriculumController(IUnitOfWork unitOfWork, LearnAIDbContext dbContext)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
        }

        [HttpGet("{weekKey}")]
        public async Task<IActionResult> GetWeek(string weekKey, [FromQuery] string userId = "default-user")
        {
            var week = await _unitOfWork.CurriculumWeeks.GetByWeekKeyAsync(weekKey);
            if (week == null)
                return NotFound(new { message = $"Week '{weekKey}' not found." });

            var userProgress = await _unitOfWork.UserProgress.GetByUserKeyAsync(userId);
            var completedItemUids = userProgress
                .Where(p => p.IsCompleted)
                .Select(p => p.ItemUid)
                .ToHashSet();

            var result = new
            {
                uid = week.Uid,
                weekKey = week.WeekKey,
                title = week.Title,
                days = (week.Days ?? Enumerable.Empty<CurriculumDay>())
                    .OrderBy(d => d.SortOrder)
                    .Select(d => new
                    {
                        uid = d.Uid,
                        dayNum = d.DayNum,
                        dayTitle = d.DayTitle,
                        sections = (d.Sections ?? Enumerable.Empty<CurriculumSection>())
                            .OrderBy(s => s.SortOrder)
                            .Select(s => new
                            {
                                uid = s.Uid,
                                title = s.Title,
                                icon = s.Icon,
                                textColor = s.TextColor,
                                items = (s.Items ?? Enumerable.Empty<CurriculumItem>())
                                    .OrderBy(i => i.SortOrder)
                                    .Select(i => new
                                    {
                                        uid = i.Uid,
                                        label = i.Label,
                                        answer = i.Answer,
                                        isCompleted = completedItemUids.Contains(i.Uid)
                                    })
                            })
                    })
            };

            return Ok(result);
        }

        [HttpPost("progress")]
        public async Task<IActionResult> UpdateProgress([FromBody] ApiItemProgressRequest request)
        {
            if (request == null || request.ItemUid == Guid.Empty)
                return BadRequest(new { success = false, message = "A valid ItemUid is required." });

            string userKey = string.IsNullOrWhiteSpace(request.UserId) ? "default-user" : request.UserId;

            if (!request.IsCompleted)
            {
                await _dbContext.UserItemProgress
                    .IgnoreQueryFilters()
                    .Where(p => p.UserKey == userKey && p.ItemUid == request.ItemUid)
                    .ExecuteDeleteAsync();

                return Ok(new { success = true, deleted = true });
            }

            var existing = await _dbContext.UserItemProgress
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.UserKey == userKey && p.ItemUid == request.ItemUid);

            if (existing == null)
            {
                await _dbContext.UserItemProgress.AddAsync(new UserItemProgress
                {
                    Uid = Guid.NewGuid(),
                    UserKey = userKey,
                    UserUid = request.UserUid,
                    ItemUid = request.ItemUid,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                existing.IsActive = true;
                existing.DeleteDate = null;
                existing.UserUid ??= request.UserUid;
                existing.IsCompleted = true;
                existing.CompletedAt = DateTime.UtcNow;
                _dbContext.UserItemProgress.Update(existing);
            }

            await _dbContext.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpGet("progress/summary")]
        public async Task<IActionResult> GetProgressSummary([FromQuery] string userId = "default-user")
        {
            var weeks = await _unitOfWork.CurriculumWeeks.GetFullCurriculumAsync();
            var userProgress = await _unitOfWork.UserProgress.GetByUserKeyAsync(userId);
            var completedUids = userProgress
                .Where(p => p.IsCompleted)
                .Select(p => p.ItemUid)
                .ToHashSet();

            var weekSummaries = new Dictionary<string, object>();
            int totalItemsAllWeeks = 0;
            int completedItemsAllWeeks = 0;

            foreach (var week in weeks)
            {
                var allItems = (week.Days ?? Enumerable.Empty<CurriculumDay>())
                    .SelectMany(d => d.Sections ?? Enumerable.Empty<CurriculumSection>())
                    .SelectMany(s => s.Items ?? Enumerable.Empty<CurriculumItem>())
                    .ToList();

                int total = allItems.Count;
                int completed = allItems.Count(i => completedUids.Contains(i.Uid));
                int percentage = total > 0 ? (int)Math.Round((double)completed / total * 100) : 0;

                totalItemsAllWeeks += total;
                completedItemsAllWeeks += completed;

                weekSummaries[week.WeekKey] = new
                {
                    total,
                    completed,
                    percentage
                };
            }

            int overallPercentage = totalItemsAllWeeks > 0
                ? (int)Math.Round((double)completedItemsAllWeeks / totalItemsAllWeeks * 100)
                : 0;

            return Ok(new
            {
                total = totalItemsAllWeeks,
                completed = completedItemsAllWeeks,
                percentage = overallPercentage,
                weeks = weekSummaries
            });
        }

        [HttpPost("progress/reset")]
        public async Task<IActionResult> ResetProgress([FromBody] ApiResetProgressRequest? request)
        {
            string userKey = string.IsNullOrWhiteSpace(request?.UserId) ? "default-user" : request.UserId;

            IQueryable<UserItemProgress> query = _dbContext.UserItemProgress
                .IgnoreQueryFilters()
                .Where(p => p.UserKey == userKey);

            if (!string.IsNullOrWhiteSpace(request?.WeekKey))
            {
                var week = await _unitOfWork.CurriculumWeeks.GetByWeekKeyAsync(request.WeekKey);
                if (week != null)
                {
                    var weekItemUids = (week.Days ?? Enumerable.Empty<CurriculumDay>())
                        .SelectMany(d => d.Sections ?? Enumerable.Empty<CurriculumSection>())
                        .SelectMany(s => s.Items ?? Enumerable.Empty<CurriculumItem>())
                        .Select(i => i.Uid)
                        .ToHashSet();

                    query = query.Where(p => weekItemUids.Contains(p.ItemUid));
                }
            }

            int deletedCount = await query.ExecuteDeleteAsync();
            return Ok(new { success = true, deletedCount });
        }
    }

    public class ApiItemProgressRequest
    {
        public string? UserId { get; set; }
        public Guid? UserUid { get; set; }
        public Guid ItemUid { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class ApiResetProgressRequest
    {
        public string? UserId { get; set; }
        public string? WeekKey { get; set; }
    }
}
