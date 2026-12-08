using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LearnAI.Data.Seeding
{
    public static class CurriculumSeeder
    {
        public static async Task SeedFromJsonAsync(LearnAIDbContext db, string jsonFilePath)
        {
            try
            {
                if (await db.CurriculumWeeks.IgnoreQueryFilters().AnyAsync() || !File.Exists(jsonFilePath))
                    return;
            }
            catch
            {
                return;
            }

            string json = await File.ReadAllTextAsync(jsonFilePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var rawWeeks = JsonSerializer.Deserialize<Dictionary<string, WeekSeedDto>>(json, options);

            if (rawWeeks == null) return;

            var now = DateTime.UtcNow;
            int weekOrder = 1;

            foreach (var (weekKey, weekDto) in rawWeeks)
            {
                var weekUid = Guid.NewGuid();
                var week = new CurriculumWeek
                {
                    Uid = weekUid,
                    WeekKey = weekKey,
                    Title = weekDto.Title ?? weekKey,
                    SortOrder = weekOrder++,
                    CreateDate = now,
                    IsActive = true,
                    Days = []
                };

                int dayOrder = 1;
                foreach (var dayDto in weekDto.Days ?? [])
                {
                    var dayUid = Guid.NewGuid();
                    var day = new CurriculumDay
                    {
                        Uid = dayUid,
                        WeekUid = weekUid,
                        DayNum = dayDto.DayNum ?? $"Day {dayOrder}",
                        DayTitle = dayDto.DayTitle ?? dayOrder.ToString(),
                        SortOrder = dayOrder++,
                        CreateDate = now,
                        IsActive = true,
                        Sections = []
                    };

                    int secOrder = 1;
                    foreach (var secDto in dayDto.Sections ?? [])
                    {
                        var secUid = Guid.NewGuid();
                        var section = new CurriculumSection
                        {
                            Uid = secUid,
                            DayUid = dayUid,
                            Title = secDto.Title ?? "Section",
                            Icon = secDto.Icon ?? "📘",
                            TextColor = secDto.TextColor ?? "text-primary",
                            SortOrder = secOrder++,
                            CreateDate = now,
                            IsActive = true,
                            Items = []
                        };

                        int itemOrder = 1;
                        foreach (var itemDto in secDto.Items ?? [])
                        {
                            if (string.IsNullOrWhiteSpace(itemDto.Label)) continue;

                            section.Items.Add(new CurriculumItem
                            {
                                Uid = Guid.NewGuid(),
                                SectionUid = secUid,
                                Label = itemDto.Label,
                                Answer = itemDto.Answer,
                                SortOrder = itemOrder++,
                                CreateDate = now,
                                IsActive = true
                            });
                        }

                        day.Sections.Add(section);
                    }

                    week.Days.Add(day);
                }

                db.CurriculumWeeks.Add(week);
            }

            await db.SaveChangesAsync();
        }

        private class WeekSeedDto
        {
            [JsonPropertyName("title")] public string? Title { get; set; }
            [JsonPropertyName("days")] public List<DaySeedDto>? Days { get; set; }
        }

        private class DaySeedDto
        {
            [JsonPropertyName("dayNum")] public string? DayNum { get; set; }
            [JsonPropertyName("dayTitle")] public string? DayTitle { get; set; }
            [JsonPropertyName("sections")] public List<SectionSeedDto>? Sections { get; set; }
        }

        private class SectionSeedDto
        {
            [JsonPropertyName("title")] public string? Title { get; set; }
            [JsonPropertyName("icon")] public string? Icon { get; set; }
            [JsonPropertyName("textColor")] public string? TextColor { get; set; }
            [JsonPropertyName("items")] public List<ItemSeedDto>? Items { get; set; }
        }

        private class ItemSeedDto
        {
            [JsonPropertyName("label")] public string? Label { get; set; }
            [JsonPropertyName("answer")] public string? Answer { get; set; }
        }
    }
}
