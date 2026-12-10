using Catalog.Core.Entities;
using Shared.Repositories.Mongo;

namespace Catalog.Core.Repositories
{
    public interface IProductRepository : IMongoDbRepository<Product>
    {
        //Task<IEnumerable<Product>> GetAllProductsAsync();
        //Task<Pagination<Product>> Search(CatalogSpecParams specParams);
        Task<IEnumerable<Product>> GetProductsByNameAsync(string name);
        Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand);
        //Task<Product?> GetProductAsync(string productId);
        //Task<Product> CreateProductAsync(Product product);
        //Task<bool> UpdateProductAsync(Product product);
        //Task<bool> DeleteProductAsync(string productId);
    }
}
