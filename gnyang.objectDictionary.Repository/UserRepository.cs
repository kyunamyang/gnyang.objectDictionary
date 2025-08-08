using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Repository
{
    public class UserRepository : RepositoryBase<User>, IGenericCommandRepository<User>, IGenericQueryRepository<User>
    {
        public UserRepository(ICrud<User> db) : base(db)
        {

        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            return (User)await db.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllAsync(IDictionary<string, string> conditions)
        {
            return (IEnumerable<User>)await db.GetAllAsync(conditions);
        }

        public async Task CreateAsync(User u)
        {
            await db.CreateAsync(u);
        }

        public async Task UpdateAsync(User u)
        {
            await db.UpdateAsync(u);
        }

        public async Task DeleteAsync(Guid id)
        {
            await db.DeleteAsync(id);
        }
    }
}
