using Catalog.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Shared.Repositories.Mongo
{
    public abstract class MongoDbRepository<TOptions, TEntity>: IMongoDbRepository<TEntity>
        where TEntity : MongoBaseEntity
        where TOptions : MongoDbSettings
    {
        protected readonly IMongoDatabase? _db;
        protected readonly IMongoCollection<TEntity> _items;

        public MongoDbRepository(IMongoClient client, IOptions<TOptions> options, string collectionName)
        {
            _db = client.GetDatabase(options.Value.DatabaseName);
            _items = _db.GetCollection<TEntity>(collectionName);
        }

        public IQueryable<TEntity> GetAll()
        {
            return _items.AsQueryable();
        }

        public async Task<TEntity?> GetById(Guid id)
        {
            return await _items.Find((TEntity entity) => entity.Id == id).FirstOrDefaultAsync();
        }

        public async Task<TEntity> Create(TEntity entity)
        {
            await _items.InsertOneAsync(entity);
            return entity;
        }

        public async Task<bool> Update(TEntity entity)
        {
            ReplaceOneResult? updatedEntity = await _items.ReplaceOneAsync((TEntity e) => e.Id == entity.Id, entity);
            return updatedEntity.IsAcknowledged && updatedEntity.MatchedCount > 0;
        }

        public async Task<bool> Delete(Guid id)
        {
            DeleteResult? deletedEntity = await _items.DeleteOneAsync((TEntity e) => e.Id == id);
            return deletedEntity.IsAcknowledged && deletedEntity.DeletedCount > 0;
        }
    }
}
