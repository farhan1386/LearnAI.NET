using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class CurriculumItemRepository : Repository<CurriculumItem>, ICurriculumItemRepository
    {
        public CurriculumItemRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CurriculumItem>> GetBySectionUidAsync(Guid sectionUid)
        {
            return await _dbSet.AsNoTracking()
                               .Where(i => i.SectionUid == sectionUid)
                               .OrderBy(i => i.SortOrder)
                               .ToListAsync();
        }

        public async Task<IEnumerable<CurriculumItem>> SearchByLabelAsync(string keyword)
        {
            return await _dbSet.AsNoTracking()
                               .Where(i => i.Label.Contains(keyword))
                               .OrderBy(i => i.SortOrder)
                               .ToListAsync();
        }
    }
}
