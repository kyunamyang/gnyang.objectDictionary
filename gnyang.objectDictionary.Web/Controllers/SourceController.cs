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
    public class SourceController : Common.ControllerBase
    {
        private readonly IGenericService<SourceViewModel> service;

        public SourceController(IGenericService<SourceViewModel> service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<SourceViewModel>> Get()
        {
            var conditions = new ConcurrentDictionary<string, string>();

            return await service.GetAllAsync(conditions);
        }

        [HttpGet("{id}")]
        public async Task<SourceViewModel> Get(Guid id)
        {
            return await service.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task Post([FromBody] SourceViewModel s)
        {
            if (s.Id == null)
            {
                s.Id = Guid.NewGuid().ToString();
            }

            // [TEMP] UserId 채우기
            s.User = GetCurrentUser();

            await service.CreateAsync(s);
        }

        [HttpPut("{id}")]
        public async Task Put(string id, [FromBody] SourceViewModel s)
        {
            // [TEMP] UserId 채우기
            s.User = GetCurrentUser();

            await service.UpdateAsync(s);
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
