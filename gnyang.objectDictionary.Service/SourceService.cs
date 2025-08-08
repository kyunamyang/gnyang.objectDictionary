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
    public class SourceService : ServiceBase, IGenericService<SourceViewModel>
    {
        private readonly IMapper mapper;
        private readonly IGenericCommandRepository<Source> sourceCommandRepository;
        private readonly IGenericQueryRepository<Source> sourceQueryRepository;
        private readonly IGenericQueryRepository<User> userQueryRepository;
        private readonly IGenericQueryRepository<Model> modelQueryRepository;

        public SourceService(IMapper mapper,
            IGenericCommandRepository<Source> sourceCommandRepository,
            IGenericQueryRepository<Source> sourceQueryRepository,
            IGenericQueryRepository<User> userQueryRepository,
            IGenericQueryRepository<Model> modelQueryRepository)
        {
            this.mapper = mapper;
            this.sourceQueryRepository = sourceQueryRepository;
            this.sourceCommandRepository = sourceCommandRepository;
            this.userQueryRepository = userQueryRepository;
            this.modelQueryRepository = modelQueryRepository;
        }

        // 자식 개체까지 조회하여 리턴
        public async Task<SourceViewModel> GetByIdAsync(Guid id)
        {
            var source = await sourceQueryRepository.GetByIdAsync(id);
            var user = await userQueryRepository.GetByIdAsync(new Guid(source.UserId));

            var sourceViewModel = mapper.Map<SourceViewModel>(source);
            var userViewModel = mapper.Map<UserViewModel>(user);
            var modelViewModel = await modelQueryRepository.GetByIdAsync(new Guid(source.ModelId));

            sourceViewModel.User = userViewModel;
            sourceViewModel.Model = mapper.Map<ModelViewModel>(modelViewModel);

            return sourceViewModel;
        }

        public async Task<IEnumerable<SourceViewModel>> GetAllAsync(IDictionary<string, string> conditions)
        {
            var sources = await sourceQueryRepository.GetAllAsync(conditions);
            return mapper.Map<IEnumerable<SourceViewModel>>(sources);
        }

        public async Task CreateAsync(SourceViewModel sourceViewModel)
        {
            var source = mapper.Map<Source>(sourceViewModel);
            await sourceCommandRepository.CreateAsync(source);
        }

        public async Task UpdateAsync(SourceViewModel sourceViewModel)
        {
            var source = mapper.Map<Source>(sourceViewModel);
            await sourceCommandRepository.UpdateAsync(source);
        }

        public async Task DeleteAsync(Guid id)
        {
            await sourceCommandRepository.DeleteAsync(id);
        }
    }
}
