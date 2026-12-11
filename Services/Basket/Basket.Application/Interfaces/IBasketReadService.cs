using Basket.Core.Entities;

namespace Basket.Application.Interfaces
{
    public interface IBasketReadService
    {
        Task<ShoppingCart> GetBasketForUserId(Guid userId);
        Task<ShoppingCart?> TryToGetBasketForUserId(Guid userId);
    }
}
