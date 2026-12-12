using Basket.Core.Entities;
using Basket.Core.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Shared.DependencyInjection;
using System.Text.Json;

namespace Basket.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository, IScopedService
    {
        private readonly IDistributedCache _redisCache;

        public BasketRepository(IDistributedCache redisCache)
        {
            _redisCache = redisCache;
        }

        public async Task DeleteAsync(string key)
        {
            await _redisCache.RemoveAsync(key);
        }

        public async Task<ShoppingCart?> GetAsync(string key)
        {
            string? basket = await _redisCache.GetStringAsync(key);

            if (string.IsNullOrEmpty(basket))
            {
                return null;
            }

            return JsonSerializer.Deserialize<ShoppingCart>(basket);
        }

        public async Task<ShoppingCart> UpsertAsync(ShoppingCart entity)
        {
            await _redisCache.SetStringAsync(entity.UserId.ToString(), JsonSerializer.Serialize(entity));
            return (await GetAsync(entity.UserId.ToString()))!;
        }
    }
}
