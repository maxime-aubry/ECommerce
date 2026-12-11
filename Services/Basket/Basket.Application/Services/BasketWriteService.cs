using Basket.Application.Interfaces;
using Basket.Core.Entities;
using Basket.Core.Repositories;
using Shared.DependencyInjection;

namespace Basket.Application.Services
{
    public class BasketWriteService : IBasketWriteService, IScopedService
    {
        private readonly IBasketRepository _basketRepository;

        public BasketWriteService(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<ShoppingCart> UpsertAsync(ShoppingCart entity)
        {
            return await _basketRepository.UpsertAsync(entity);
        }

        public async Task DeleteByUserIdAsync(Guid userId)
        {
            await _basketRepository.DeleteAsync(userId.ToString());
        }
    }
}
