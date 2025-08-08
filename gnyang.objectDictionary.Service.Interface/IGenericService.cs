using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using gnyang.objectDictionary.Common;

namespace gnyang.objectDictionary.Service.Interface
{
    public interface IGenericService<T> where T : ViewModelBase
    {
        Task CreateAsync(T t);
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync(IDictionary<string, string> conditions);
        Task UpdateAsync(T t);
        Task DeleteAsync(Guid id);
    }
}
