using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Repository
{
    public class SourceRepository : RepositoryBase<Source>, IGenericCommandRepository<Source>, IGenericQueryRepository<Source>
    {
        public SourceRepository(ICrud<Source> db) : base(db)
        {

        }

        public async Task<Source> GetByIdAsync(Guid id)
        {
            return (Source)await db.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Source>> GetAllAsync(IDictionary<string, string> conditions)
        {
            return (IEnumerable<Source>)await db.GetAllAsync(conditions);
        }

        public async Task CreateAsync(Source s)
        {
            await db.CreateAsync(s);
        }

        public async Task UpdateAsync(Source s)
        {
            await db.UpdateAsync(s);
        }

        public async Task DeleteAsync(Guid id)
        {
            await db.DeleteAsync(id);
        }
    }
}
