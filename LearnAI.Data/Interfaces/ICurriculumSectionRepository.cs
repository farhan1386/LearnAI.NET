using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface ICurriculumSectionRepository : IRepository<CurriculumSection>
    {
        Task<IEnumerable<CurriculumSection>> GetByDayUidAsync(Guid dayUid);
        Task<CurriculumSection?> GetSectionWithItemsAsync(Guid sectionUid);
    }
}