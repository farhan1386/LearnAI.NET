using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface ICurriculumItemRepository : IRepository<CurriculumItem>
    {
        Task<IEnumerable<CurriculumItem>> GetBySectionUidAsync(Guid sectionUid);
        Task<IEnumerable<CurriculumItem>> SearchByLabelAsync(string keyword);
    }
}