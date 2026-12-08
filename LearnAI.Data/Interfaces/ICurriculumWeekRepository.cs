using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface ICurriculumWeekRepository : IRepository<CurriculumWeek>
    {
        Task<IEnumerable<CurriculumWeek>> GetAllOrderedAsync();
        Task<IEnumerable<CurriculumWeek>> GetFullCurriculumAsync();
        Task<CurriculumWeek?> GetByWeekKeyAsync(string weekKey);
        Task<CurriculumWeek?> GetWeekWithDetailsAsync(Guid weekUid);
    }
}