using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using gnyang.objectDictionary.Common;

namespace gnyang.objectDictionary.Repository.Interface
{
    public interface IGenericCommandRepository<T> where T : EntityBase
    {
        Task CreateAsync(T t);
        Task UpdateAsync(T t);
        Task DeleteAsync(Guid id);
    }
}