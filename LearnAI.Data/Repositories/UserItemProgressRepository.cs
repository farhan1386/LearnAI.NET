using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class UserItemProgressRepository : Repository<UserItemProgress>, IUserItemProgressRepository
    {
        public UserItemProgressRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<UserItemProgress>> GetByUserKeyAsync(string userKey)
        {
            return await _dbSet.AsNoTracking()
                               .Where(p => p.UserKey == userKey)
                               .ToListAsync();
        }

        public async Task<IEnumerable<UserItemProgress>> GetByUserUidAsync(Guid userUid)
        {
            return await _dbSet.AsNoTracking()
                               .Where(p => p.UserUid == userUid)
                               .ToListAsync();
        }

        public async Task<UserItemProgress?> GetByUserAndItemAsync(string userKey, Guid itemUid)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.UserKey == userKey && p.ItemUid == itemUid);
        }

        public async Task<int> GetCompletedCountAsync(string userKey)
        {
            return await _dbSet.AsNoTracking()
                               .CountAsync(p => p.UserKey == userKey && p.IsCompleted);
        }

        public async Task ToggleCompletionAsync(string userKey, Guid itemUid, Guid? userUid = null)
        {
            var existing = await _dbSet.IgnoreQueryFilters()
                                       .FirstOrDefaultAsync(p => p.UserKey == userKey && p.ItemUid == itemUid);

            if (existing == null)
            {
                await _dbSet.AddAsync(new UserItemProgress
                {
                    Uid = Guid.NewGuid(),
                    UserKey = userKey,
                    UserUid = userUid,
                    ItemUid = itemUid,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }
            else
            {
                existing.IsActive = true;
                existing.DeleteDate = null;
                existing.UserUid ??= userUid;
                existing.IsCompleted = !existing.IsCompleted;
                existing.CompletedAt = existing.IsCompleted ? DateTime.UtcNow : null;
                _dbSet.Update(existing);
            }

            await _context.SaveChangesAsync();
        }
    }
}