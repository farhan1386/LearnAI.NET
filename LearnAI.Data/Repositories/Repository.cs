using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseModel
    {
        protected readonly LearnAIDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(LearnAIDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> Get()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllActive()
        {
            return await _dbSet.AsNoTracking()
                               .Where(x => x.IsActive)
                               .ToListAsync();
        }

        public async Task<T> Find(Guid uid)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Uid == uid && x.IsActive);
        }

        public async Task Add(T model)
        {
            if (model.Uid == Guid.Empty)
            {
                model.Uid = Guid.NewGuid();
            }

            model.CreateDate = DateTime.UtcNow;
            model.IsActive = true;

            await _dbSet.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public async Task Update(T model)
        {
            model.UpdateDate = DateTime.UtcNow;

            _dbSet.Update(model);
            await _context.SaveChangesAsync();
        }

        public async Task Remove(T model)
        {
            model.IsActive = false;
            model.DeleteDate = DateTime.UtcNow;

            _dbSet.Update(model);
            await _context.SaveChangesAsync();
        }
    }
}