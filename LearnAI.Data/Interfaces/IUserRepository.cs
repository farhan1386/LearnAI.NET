using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface IUserRepository : IRepository<AppUserModel>
    {
        Task<AppUserModel?> GetByEmailAsync(string email);
        Task<AppUserModel?> GetByPhoneAsync(string phone);
        Task<bool> EmailExistsAsync(string email);
    }
}