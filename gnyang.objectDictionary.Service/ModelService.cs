using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Transactions;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using gnyang.objectDictionary.Common;
using gnyang.objectDictionary.Entity;
using gnyang.objectDictionary.ViewModel;
using gnyang.objectDictionary.Service.Interface;
using gnyang.objectDictionary.Repository.Interface;

namespace gnyang.objectDictionary.Service
{
    public class ModelService : ServiceBase, IGenericService<ModelViewModel>
    {
        private readonly IMapper mapper;
        private readonly IGenericCommandRepository<Model> modelCommandRepository;
        private readonly IGenericQueryRepository<Model> modelQueryRepository;
        private readonly IGenericQueryRepository<Field> fieldQueryRepository;
        private readonly IGenericQueryRepository<User> userQueryRepository;

        public ModelService(IMapper mapper,
            IGenericCommandRepository<Model> modelCommandRepository,
            IGenericQueryRepository<Model> modelQueryRepository,
            IGenericQueryRepository<Field> fieldQueryRepository,
            IGenericQueryRepository<User> userQueryRepository)
        {
            this.mapper = mapper;
            this.modelCommandRepository = modelCommandRepository;
            this.modelQueryRepository = modelQueryRepository;
            this.fieldQueryRepository = fieldQueryRepository;
            this.userQueryRepository = userQueryRepository;
        }

        // 자식 개체까지 조회하여 리턴
        public async Task<ModelViewModel> GetByIdAsync(Guid id)
        {
            var model = await modelQueryRepository.GetByIdAsync(id);

            var conditions = new ConcurrentDictionary<string, string>();
            conditions.TryAdd("ModelId", id.ToString());

            var fields = await fieldQueryRepository.GetAllAsync(conditions);
            var user = await userQueryRepository.GetByIdAsync(new Guid(model.UserId));

            var modelViewModel = mapper.Map<ModelViewModel>(model);
            var fieldViewModels = mapper.Map<IEnumerable<FieldViewModel>>(fields);
            var userViewModel = mapper.Map<UserViewModel>(user);

            modelViewModel.Fields = fieldViewModels.ToList();
            modelViewModel.User = userViewModel;

            return modelViewModel;
        }

        public async Task<IEnumerable<ModelViewModel>> GetAllAsync(IDictionary<string, string> conditions)
        {
            var models = await modelQueryRepository.GetAllAsync(conditions);
            return mapper.Map<IEnumerable<ModelViewModel>>(models);
        }

        public async Task CreateAsync(ModelViewModel modelViewModel)
        {
            var model = mapper.Map<Model>(modelViewModel);
            //using(TransactionScope scope = new TransactionScope())
            //{
            //    modelCommandRepository.Create(model);
            //    scope.Complete();
            //}
            await modelCommandRepository.CreateAsync(model);
        }

        public async Task UpdateAsync(ModelViewModel modelViewModel)
        {
            var model = mapper.Map<Model>(modelViewModel);
            await modelCommandRepository.UpdateAsync(model);
        }

        public async Task DeleteAsync(Guid id)
        {
            await modelCommandRepository.DeleteAsync(id);
        }
    }
}
