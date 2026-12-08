using LearnAI.Data.Context;
using LearnAI.Data.Entities;
using LearnAI.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnAI.Data.Repositories
{
    public class UserRepository : Repository<AppUserModel>, IUserRepository
    {
        public UserRepository(LearnAIDbContext context) : base(context)
        {
        }

        public async Task<AppUserModel?> GetByEmailAsync(string email)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<AppUserModel?> GetByPhoneAsync(string phone)
        {
            return await _dbSet.AsNoTracking()
                               .FirstOrDefaultAsync(u => u.Phone == phone);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AsNoTracking()
                               .AnyAsync(u => u.Email == email);
        }
    }
}