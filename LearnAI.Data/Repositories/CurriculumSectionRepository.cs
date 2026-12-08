using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class CurriculumSectionRepository : Repository<CurriculumSection>, ICurriculumSectionRepository
    {
        public CurriculumSectionRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CurriculumSection>> GetByDayUidAsync(Guid dayUid)
        {
            return await _dbSet.AsNoTracking()
                               .Where(s => s.DayUid == dayUid)
                               .OrderBy(s => s.SortOrder)
                               .ToListAsync();
        }

        public async Task<CurriculumSection?> GetSectionWithItemsAsync(Guid sectionUid)
        {
            return await _dbSet.AsNoTracking()
                               .Include(s => s.Items!.OrderBy(i => i.SortOrder))
                               .FirstOrDefaultAsync(s => s.Uid == sectionUid);
        }
    }
}
