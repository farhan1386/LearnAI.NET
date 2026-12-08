using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface ICurriculumDayRepository : IRepository<CurriculumDay>
    {
        Task<IEnumerable<CurriculumDay>> GetByWeekUidAsync(Guid weekUid);
        Task<CurriculumDay?> GetDayWithSectionsAsync(Guid dayUid);
    }
}