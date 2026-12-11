using Basket.Application.Commands;
using Basket.Application.Interfaces;
using Basket.Application.Mappers;
using Basket.Application.Responses;
using Basket.Core.Entities;
using MediatR;

namespace Basket.Application.Handlers
{
    public class UpsertShoppingCartCommandHandler : IRequestHandler<UpsertShoppingCartCommand, ShoppingCartResponse>
    {
        private readonly IBasketWriteService _basketWriteService;

        public UpsertShoppingCartCommandHandler(IBasketWriteService basketWriteService)
        {
            _basketWriteService = basketWriteService;
        }

        public async Task<ShoppingCartResponse> Handle(UpsertShoppingCartCommand request, CancellationToken cancellationToken)
        {
            ShoppingCart shoppingCartEntity = request.ToEntity();
            ShoppingCart updatedCart = await _basketWriteService.UpsertAsync(shoppingCartEntity);
            return updatedCart.ToResponse();
        }
    }
}
