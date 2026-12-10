using Catalog.Application.Interfaces;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using MongoDB.Driver.Linq;
using Shared.DependencyInjection;

namespace Catalog.Application.Services
{
    public class BrandReadService : IBrandReadService, IScopedService
    {
        private readonly IBrandRepository _brandRepository;

        public BrandReadService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<IEnumerable<ProductBrand>> GetAllBrandsAsync()
        {
            return await _brandRepository.GetAll().ToListAsync();
        }

        public async Task<ProductBrand> GetBrandAsync(Guid brandId)
        {
            return await _brandRepository.GetById(brandId) ?? throw new ArgumentException($"Brand with ID {brandId} not found.");
        }

        public async Task<ProductBrand?> TryToGetBrandAsync(Guid brandId)
        {
            return await _brandRepository.GetById(brandId);
        }
    }
}
