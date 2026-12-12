using Basket.Application.Interfaces;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using Shared.DependencyInjection;

namespace Basket.Application.Services
{
    public class BasketReadService : IBasketReadService, IScopedService
    {
        private readonly IBasketRepository _basketRepository;

        public BasketReadService(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<ShoppingCart> GetBasketForUserId(Guid userId)
        {
            return await _basketRepository.GetAsync(userId.ToString()) ?? throw new KeyNotFoundException($"Shopping Cart for User ID {userId} not found.");
        }

        public async Task<ShoppingCart?> TryToGetBasketForUserId(Guid userId)
        {
            return await _basketRepository.GetAsync(userId.ToString());
        }
    }
}
