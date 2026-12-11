using Basket.Core.Entities;
using Shared.Repositories.Redis;

namespace Basket.Core.Repositories
{
    public interface IBasketRepository : IRedisRepository<ShoppingCart>;
}
