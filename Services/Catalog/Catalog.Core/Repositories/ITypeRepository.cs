using Catalog.Core.Entities;
using Shared.Repositories.Mongo;

namespace Catalog.Core.Repositories
{
    public interface ITypeRepository : IMongoDbRepository<ProductType>;
}
