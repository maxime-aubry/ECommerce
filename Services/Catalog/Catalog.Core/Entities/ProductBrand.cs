using MongoDB.Bson.Serialization.Attributes;
using Shared.Repositories.Mongo;

namespace Catalog.Core.Entities
{
    public class ProductBrand : MongoBaseEntity
    {
        [BsonElement("Name")]
        public required string Name { get; set; }
    }
}
