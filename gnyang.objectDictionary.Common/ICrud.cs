using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace gnyang.objectDictionary.Common
{
    public interface ICrud<T> where T : EntityBase
    {
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync(IDictionary<string, string> conditions);

        Task CreateAsync(T t);
        Task UpdateAsync(T t);
        Task DeleteAsync(Guid id);
    }
}
