using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Shared.Repositories.Mongo
{
    public abstract class MongoBaseEntity
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid? Id { get; set; } = Guid.NewGuid();
    }
}
