using Catalog.Application.Interfaces;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Shared.DependencyInjection;

namespace Catalog.Application.Services
{
    public class ProductWriteService : IProductWriteService, IScopedService
    {
        private readonly IProductRepository _productRepository;

        public ProductWriteService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            return await _productRepository.Create(product);
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            return await _productRepository.Update(product);
        }

        public async Task<bool> DeleteProductAsync(Guid productId)
        {
            return await _productRepository.Delete(productId);
        }
    }
}
