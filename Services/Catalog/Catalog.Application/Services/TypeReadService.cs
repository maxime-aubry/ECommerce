using Catalog.Application.Interfaces;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MongoDB.Driver.Linq;
using Shared.DependencyInjection;

namespace Catalog.Application.Services
{
    public class TypeReadService : ITypeReadService, IScopedService
    {
        private readonly ITypeRepository _typeRepository;

        public TypeReadService(ITypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }

        public async Task<IEnumerable<ProductType>> GetAllTypesAsync()
        {
            return await _typeRepository.GetAll().ToListAsync();
        }

        public async Task<ProductType> GetTypeAsync(Guid typeId)
        {
            return await _typeRepository.GetById(typeId) ?? throw new KeyNotFoundException($"Type with ID '{typeId}' not found.");
        }

        public async Task<ProductType?> TryToGetTypeAsync(Guid typeId)
        {
            return await _typeRepository.GetById(typeId);
        }
    }
}
