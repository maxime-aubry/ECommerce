using Catalog.Core.Entities;
using Catalog.Core.Repositories;
using Catalog.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Shared.DependencyInjection;
using Shared.Repositories.Mongo;

namespace Catalog.Infrastructure.Repositories
{
    public class BrandRepository : MongoDbRepository<DatabaseSettings, ProductBrand>, IBrandRepository, IScopedService
    {
        public BrandRepository(IMongoClient client, IOptions<DatabaseSettings> options)
            : base(client, options, options.Value.BrandCollectionName)
        {
        }
    }
}
