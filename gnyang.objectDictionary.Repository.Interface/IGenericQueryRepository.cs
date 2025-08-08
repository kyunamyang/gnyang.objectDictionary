using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using gnyang.objectDictionary.Common;

namespace gnyang.objectDictionary.Repository.Interface
{
    public interface IGenericQueryRepository<T> where T : EntityBase
    {
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync(IDictionary<string, string> conditions);
    }
}