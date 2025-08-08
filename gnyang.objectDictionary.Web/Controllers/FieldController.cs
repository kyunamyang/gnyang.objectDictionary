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
    public class FieldController : Common.ControllerBase
    {
        private readonly IGenericService<FieldViewModel> service;

        public FieldController(IGenericService<FieldViewModel> service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<FieldViewModel>> Get()
        {
            var conditions = new ConcurrentDictionary<string, string>();

            return await service.GetAllAsync(conditions);
        }

        [HttpGet("{id}")]
        public async Task<FieldViewModel> Get(Guid id)
        {
            return await service.GetByIdAsync(id);
        }

        [HttpPost]
        public async Task Post([FromBody] FieldViewModel f)
        {
            if (f.Id == null)
            {
                f.Id = Guid.NewGuid().ToString();
            }

            // [TEMP] UserId 채우기
            f.User = GetCurrentUser();
            
            await service.CreateAsync(f);
        }

        [HttpPut("{id}")]
        public async Task Put(string id, [FromBody] FieldViewModel f)
        {
            // [TEMP] UserId 채우기
            f.User = GetCurrentUser();

            await service.UpdateAsync(f);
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
