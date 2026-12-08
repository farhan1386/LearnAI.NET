using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class CurriculumDayRepository : Repository<CurriculumDay>, ICurriculumDayRepository
    {
        public CurriculumDayRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CurriculumDay>> GetByWeekUidAsync(Guid weekUid)
        {
            return await _dbSet.AsNoTracking()
                               .Where(d => d.WeekUid == weekUid)
                               .OrderBy(d => d.SortOrder)
                               .ToListAsync();
        }

        public async Task<CurriculumDay?> GetDayWithSectionsAsync(Guid dayUid)
        {
            return await _dbSet.AsNoTracking()
                               .Include(d => d.Sections!.OrderBy(s => s.SortOrder))
                                   .ThenInclude(s => s.Items!.OrderBy(i => i.SortOrder))
                               .FirstOrDefaultAsync(d => d.Uid == dayUid);
        }
    }
}
