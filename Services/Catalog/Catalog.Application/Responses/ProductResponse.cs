using Catalog.Core.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Catalog.Application.Responses
{
    public record ProductResponse
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required string Summary { get; init; }
        public required string Description { get; init; }
        public required string ImageFile { get; init; }
        public required ProductBrand Brand { get; init; }
        public required ProductType Type { get; init; }
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; init; }
        public DateTimeOffset CreatedDate { get; init; }
    }
}
