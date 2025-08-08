using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Repository
{
    public class AccountRepository : RepositoryBase<Account>, IGenericCommandRepository<Account>, IGenericQueryRepository<Account>
    {
        public AccountRepository(ICrud<Account> db) : base(db)
        {

        }

        public async Task<Account> GetByIdAsync(Guid id)
        {
            return (Account)await db.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Account>> GetAllAsync(IDictionary<string, string> conditions)
        {
            return (IEnumerable<Account>)await db.GetAllAsync(conditions);
        }

        public async Task CreateAsync(Account a)
        {
            await db.CreateAsync(a);
        }

        public async Task UpdateAsync(Account a)
        {
            await db.UpdateAsync(a);
        }

        public async Task DeleteAsync(Guid id)
        {
            await db.DeleteAsync(id);
        }
    }
}
