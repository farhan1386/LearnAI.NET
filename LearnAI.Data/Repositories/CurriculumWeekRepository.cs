using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class CurriculumWeekRepository : Repository<CurriculumWeek>, ICurriculumWeekRepository
    {
        public CurriculumWeekRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CurriculumWeek>> GetAllOrderedAsync()
        {
            return await _dbSet.AsNoTracking()
                               .OrderBy(w => w.SortOrder)
                               .ToListAsync();
        }

        public async Task<IEnumerable<CurriculumWeek>> GetFullCurriculumAsync()
        {
            return await _dbSet.AsNoTracking()
                               .Include(w => w.Days!.OrderBy(d => d.SortOrder))
                                   .ThenInclude(d => d.Sections!.OrderBy(s => s.SortOrder))
                                       .ThenInclude(s => s.Items!.OrderBy(i => i.SortOrder))
                               .OrderBy(w => w.SortOrder)
                               .ToListAsync();
        }

        public async Task<CurriculumWeek?> GetByWeekKeyAsync(string weekKey)
        {
            return await _dbSet.AsNoTracking()
                               .Include(w => w.Days!.OrderBy(d => d.SortOrder))
                                   .ThenInclude(d => d.Sections!.OrderBy(s => s.SortOrder))
                                       .ThenInclude(s => s.Items!.OrderBy(i => i.SortOrder))
                               .FirstOrDefaultAsync(w => w.WeekKey == weekKey);
        }

        public async Task<CurriculumWeek?> GetWeekWithDetailsAsync(Guid weekUid)
        {
            return await _dbSet.AsNoTracking()
                               .Include(w => w.Days!.OrderBy(d => d.SortOrder))
                                   .ThenInclude(d => d.Sections!.OrderBy(s => s.SortOrder))
                                       .ThenInclude(s => s.Items!.OrderBy(i => i.SortOrder))
                               .FirstOrDefaultAsync(w => w.Uid == weekUid);
        }
    }
}