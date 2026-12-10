using Catalog.Core.Entities;
using Shared.Repositories.Mongo;

namespace Catalog.Core.Repositories
{
    public interface IBrandRepository : IMongoDbRepository<ProductBrand>;
}
