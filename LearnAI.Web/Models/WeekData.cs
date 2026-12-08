namespace LearnAI.Web.Models
{
    public class WeekData
    {
        public Guid Uid { get; set; }
        public string? Title { get; set; }
        public List<DayData>? Days { get; set; }
    }

    public class DayData
    {
        public Guid Uid { get; set; }
        public string? DayNum { get; set; }
        public string? DayTitle { get; set; }
        public List<SectionData>? Sections { get; set; }
    }

    public class SectionData
    {
        public Guid Uid { get; set; }
        public string? Title { get; set; }
        public string? Icon { get; set; }
        public string? TextColor { get; set; }
        public List<ItemData>? Items { get; set; }
    }

    public class ItemData
    {
        public Guid Uid { get; set; }
        public string? Label { get; set; }
        public string? Answer { get; set; }
        public bool IsCompleted { get; set; }
    }
}
