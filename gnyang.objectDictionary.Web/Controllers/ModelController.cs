using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using gnyang.objectDictionary.ViewModel;
using gnyang.objectDictionary.Service.Interface;

namespace gnyang.objectDictionary.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelController : Common.ControllerBase
    {
        private readonly IGenericService<ModelViewModel> service;
        
        public ModelController(IGenericService<ModelViewModel> service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<ModelViewModel>> Get(string startChar)
        {
            var conditions = new ConcurrentDictionary<string, string>();

            if(!string.IsNullOrEmpty(startChar))
            {
                conditions.TryAdd("StartChar", startChar);
            }

            return await service.GetAllAsync(conditions);
        }

        [HttpGet("{id}")]
        public async Task<ModelViewModel> Get(Guid id)
        {
            return await service.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task Post([FromBody] ModelViewModel m)
        {
            if(m.Id == null)
            {
                m.Id = Guid.NewGuid().ToString();
            }

            // [TEMP] UserId 채우기
            m.User = GetCurrentUser();

            await service.CreateAsync(m);
        }

        // PUT: api/Model/82928937-2279-4F8E-AF7B-5351E9580F71
        [HttpPut("{id}")]
        public async Task Put(string id, [FromBody] ModelViewModel m)
        {
            // [TEMP] UserId 채우기
            m.User = GetCurrentUser();

            await service.UpdateAsync(m);
        }

        [HttpDelete("{id}")]
        public async Task Delete(string id)
        {
            await service.DeleteAsync(new Guid(id));
        }

        // [TEMP]
        private UserViewModel GetCurrentUser()
        {
            var user = new UserViewModel();
            user.Id = "302EFE24-DAA6-4C62-99D6-10DDFB4C1FB6";

            return user;
        }
    }
}
