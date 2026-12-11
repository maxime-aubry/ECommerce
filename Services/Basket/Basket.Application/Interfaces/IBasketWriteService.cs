using Basket.Core.Entities;

namespace Basket.Application.Interfaces
{
    public interface IBasketWriteService
    {
        Task<ShoppingCart> UpsertAsync(ShoppingCart entity);
        Task DeleteByUserIdAsync(Guid userId);
    }
}
