namespace Shared.Repositories.Mongo
{
    public interface IMongoDbRepository<TEntity> : IDbRepository<TEntity>
        where TEntity : MongoBaseEntity
    {
    }
}
