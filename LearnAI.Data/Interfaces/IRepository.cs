using LearnAI.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnAI.Data.Interfaces
{
    public interface IRepository<T> where T : BaseModel
    {
        Task<IEnumerable<T>> Get();
        Task<T> Find(Guid uid);     
        Task Add(T model);
        Task Update(T model);
        Task Remove(T model);
        Task<IEnumerable<T>> GetAllActive();
    }
}
