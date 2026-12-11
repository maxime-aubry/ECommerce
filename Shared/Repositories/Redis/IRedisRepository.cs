namespace Shared.Repositories.Redis
{
    public interface IRedisRepository<TEntity>
        where TEntity : class
    {
        Task<TEntity?> GetAsync(string key);
        Task<TEntity> UpsertAsync(TEntity entity);
        Task DeleteAsync(string key);
    }
}
