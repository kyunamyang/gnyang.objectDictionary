using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using AutoMapper;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.ViewModel;
using gnyang.objectDictionary.Service.Interface;
using gnyang.objectDictionary.Repository.Interface;
using System.Transactions;
using System.Threading.Tasks;

namespace gnyang.objectDictionary.Service
{
    public class FieldService : ServiceBase, IGenericService<FieldViewModel>
    {
        private readonly IMapper mapper;
        private readonly IGenericCommandRepository<Field> fieldCommandRepository;
        private readonly IGenericQueryRepository<Field> fieldQueryRepository;
        private readonly IGenericQueryRepository<User> userQueryRepository;
        private readonly IGenericQueryRepository<Model> modelQueryRepository;

        public FieldService(IMapper mapper,
            IGenericCommandRepository<Field> fieldCommandRepository,
            IGenericQueryRepository<Field> fieldQueryRepository,
            IGenericQueryRepository<User> userQueryRepository,
            IGenericQueryRepository<Model> modelQueryRepository)
        {
            this.mapper = mapper;
            this.fieldQueryRepository = fieldQueryRepository;
            this.fieldCommandRepository = fieldCommandRepository;
            this.userQueryRepository = userQueryRepository;
            this.modelQueryRepository = modelQueryRepository;
        }

        // 자식 개체까지 조회하여 리턴
        public async Task<FieldViewModel> GetByIdAsync(Guid id)
        {
            var field = await fieldQueryRepository.GetByIdAsync(id);
            var user = await userQueryRepository.GetByIdAsync(new Guid(field.UserId));
            var model = await modelQueryRepository.GetByIdAsync(new Guid(field.ModelId));

            var fieldViewModel = mapper.Map<FieldViewModel>(field);
            var userViewModel = mapper.Map<UserViewModel>(user);
            var modelViewModel = mapper.Map<ModelViewModel>(model);

            fieldViewModel.User = userViewModel;
            fieldViewModel.Model = modelViewModel;

            return fieldViewModel;
        }

        public async Task<IEnumerable<FieldViewModel>> GetAllAsync(IDictionary<string, string> conditions)
        {
            var fields = await fieldQueryRepository.GetAllAsync(conditions);
            return mapper.Map<IEnumerable<FieldViewModel>>(fields);
        }

        public async Task CreateAsync(FieldViewModel fieldViewModel)
        {
            var field = mapper.Map<Field>(fieldViewModel);
            await fieldCommandRepository.CreateAsync(field);
        }

        public async Task UpdateAsync(FieldViewModel fieldViewModel)
        {
            var field = mapper.Map<Field>(fieldViewModel);
            await fieldCommandRepository.UpdateAsync(field);
        }

        public async Task DeleteAsync(Guid id)
        {
            await fieldCommandRepository.DeleteAsync(id);
        }
    }
}
