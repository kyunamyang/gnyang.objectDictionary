using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Repository
{
    public class ModelRepository : RepositoryBase<Model>, IGenericCommandRepository<Model>, IGenericQueryRepository<Model>
    {
        public ModelRepository(ICrud<Model> db) : base(db)
        {

        }

        public async Task<Model> GetByIdAsync(Guid id)
        {
            return (Model)await db.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Model>> GetAllAsync(IDictionary<string, string> conditions)
        {
            return (IEnumerable<Model>)await db.GetAllAsync(conditions);
        }

        public async Task CreateAsync(Model m)
        {
            await db.CreateAsync(m);
        }

        public async Task UpdateAsync(Model m)
        {
            await db.UpdateAsync(m);
        }

        public async Task DeleteAsync(Guid id)
        {
            await db.DeleteAsync(id);
        }
    }
}
