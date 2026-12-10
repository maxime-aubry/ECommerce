namespace Shared.Repositories
{
    public interface IDbRepository<TEntity>
        where TEntity : class

    {
        IQueryable<TEntity> GetAll();
        Task<TEntity?> GetById(Guid id);
        Task<TEntity> Create(TEntity entity);
        Task<bool> Update(TEntity entity);
        Task<bool> Delete(Guid id);
    }
}
