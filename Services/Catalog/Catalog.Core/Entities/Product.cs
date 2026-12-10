using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Shared.Repositories.Mongo;

namespace Catalog.Core.Entities
{
    public class Product : MongoBaseEntity
    {
        public required string Name { get; set; }
        public required string Summary { get; set; }
        public string? Description { get; set; }
        public required string ImageFile { get; set; }
        public required ProductBrand Brand { get; set; }
        public required ProductType Type { get; set; }
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
