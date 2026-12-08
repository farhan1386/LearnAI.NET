using LearnAI.Data.Entities;

namespace LearnAI.Data.Interfaces
{
    public interface IUserItemProgressRepository : IRepository<UserItemProgress>
    {
        Task<IEnumerable<UserItemProgress>> GetByUserKeyAsync(string userKey);
        Task<IEnumerable<UserItemProgress>> GetByUserUidAsync(Guid userUid);
        Task<UserItemProgress?> GetByUserAndItemAsync(string userKey, Guid itemUid);
        Task<int> GetCompletedCountAsync(string userKey);
        Task ToggleCompletionAsync(string userKey, Guid itemUid, Guid? userUid = null);
    }
}