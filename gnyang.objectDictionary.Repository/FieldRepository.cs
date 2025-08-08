using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Repository
{
    public class FieldRepository : RepositoryBase<Field>, IGenericCommandRepository<Field>, IGenericQueryRepository<Field>
    {
        public FieldRepository(ICrud<Field> db) : base(db)
        {

        }

        public async Task<Field> GetByIdAsync(Guid id)
        {
            return (Field)await db.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Field>> GetAllAsync(IDictionary<string, string> conditions)
        {
            return (IEnumerable<Field>)await db.GetAllAsync(conditions);
        }

        public async Task CreateAsync(Field f)
        {
            await db.CreateAsync(f);
        }

        public async Task UpdateAsync(Field f)
        {
            await db.UpdateAsync(f);
        }

        public async Task DeleteAsync(Guid id)
        {
            await db.DeleteAsync(id);
        }
    }
}
