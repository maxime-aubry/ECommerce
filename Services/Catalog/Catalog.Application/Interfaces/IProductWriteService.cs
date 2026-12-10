using Catalog.Core.Entities;

namespace Catalog.Application.Interfaces
{
    public interface IProductWriteService
    {
        Task<Product> CreateProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(Guid productId);
    }
}
