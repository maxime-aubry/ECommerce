using Catalog.Core.Entities;
using Catalog.Core.Specifications;

namespace Catalog.Application.Interfaces
{
    public interface IProductReadService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Pagination<Product>> SearchProductsAsync(CatalogSpecParams specParams);
        Task<IEnumerable<Product>> GetProductsByNameAsync(string name);
        Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand);
        Task<Product> GetProductAsync(Guid productId);
        Task<Product?> TryToGetProductAsync(Guid productId);
    }
}
