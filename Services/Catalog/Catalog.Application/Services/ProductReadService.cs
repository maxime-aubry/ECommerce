using Catalog.Application.Interfaces;
using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Core.Specifications;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Shared.DependencyInjection;
using Shared.Extensions;

namespace Catalog.Application.Services
{
    public class ProductReadService : IProductReadService, IScopedService
    {
        private readonly IProductRepository _productRepository;

        public ProductReadService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAll().ToListAsync();
        }

        public async Task<Product> GetProductAsync(Guid productId)
        {
            return await _productRepository.GetById(productId) ?? throw new KeyNotFoundException($"Product with ID '{productId}' not found.");
        }

        public async Task<Product?> TryToGetProductAsync(Guid productId)
        {
            return await _productRepository.GetById(productId);
        }

        public async Task<Pagination<Product>> SearchProductsAsync(CatalogSpecParams specParams)
        {
            IQueryable<Product> query = _productRepository.GetAll();

            if (!string.IsNullOrEmpty(specParams.Search))
            {
                string search = specParams.Search.ToLowerInvariant();

                query = query.Where(product =>
                    product.Name.ToLower().Contains(search));
            }

            if (!specParams.BrandId.IsNullOrEmpty())
            {
                query = query.Where(product =>
                    product.Brand.Id == specParams.BrandId);
            }

            if (!specParams.TypeId.IsNullOrEmpty())
            {
                query = query.Where(product =>
                    product.Type.Id == specParams.TypeId);
            }

            int totalItems = await query.CountAsync();

            IReadOnlyCollection<Product> data =
                await ApplyDataFilters(specParams, query);

            return new Pagination<Product>(
                specParams.PageIndex,
                specParams.PageSize,
                totalItems,
                data);
        }

        public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand)
        {
            return await _productRepository.GetProductsByBrandAsync(brand);
        }

        public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
        {
            return await _productRepository.GetProductsByNameAsync(name);
        }

        private async Task<IReadOnlyCollection<Product>> ApplyDataFilters(
            CatalogSpecParams specParams,
            IQueryable<Product> query
        )
        {
            IOrderedQueryable<Product> sortedQuery = specParams.Sort switch
            {
                "priceAsc" => query.OrderBy(product => product.Price),
                "priceDesc" => query.OrderByDescending(product => product.Price),
                _ => query.OrderBy(product => product.Name)
            };

            return await sortedQuery
                .ThenBy(product => product.Id)
                .Skip(specParams.PageSize * (specParams.PageIndex - 1))
                .Take(specParams.PageSize)
                .ToListAsync();
        }
    }
}
