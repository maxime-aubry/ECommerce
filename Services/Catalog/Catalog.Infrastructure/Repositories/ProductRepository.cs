using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Shared.DependencyInjection;
using Shared.Repositories.Mongo;

namespace Catalog.Infrastructure.Repositories
{
    public class ProductRepository : MongoDbRepository<DatabaseSettings, Product>, IProductRepository, IScopedService
    {

        public ProductRepository(IMongoClient client, IOptions<DatabaseSettings> options)
            : base(client, options, options.Value.ProductCollectionName)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByBrandAsync(string brand)
        {
            return await _items
                .Find((Product product) => product.Brand.Name.ToLower() == brand.ToLower())
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
        {
            FilterDefinition<Product>? filter = Builders<Product>.Filter.Regex((Product product) => product.Name, new BsonRegularExpression($".*{name}.*", "i"));
            return await _items.Find(filter).ToListAsync();
        }
    }
}
