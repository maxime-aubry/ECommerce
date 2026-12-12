using Basket.Application.Interfaces;
using Basket.Application.Mappers;
using Basket.Application.Queries;
using Basket.Application.Responses;
using Basket.Core.Entities;
using MediatR;

namespace Basket.Application.Handlers
{
    public class GetBasketByUserIdQueryHandler : IRequestHandler<GetBasketByUserIdQuery, ShoppingCartResponse>
    {
        private readonly IBasketReadService _basketReadService;

        public GetBasketByUserIdQueryHandler(IBasketReadService basketReadService)
        {
            _basketReadService = basketReadService;
        }

        public async Task<ShoppingCartResponse> Handle(GetBasketByUserIdQuery request, CancellationToken cancellationToken)
        {
            ShoppingCart? shoppingCart = await _basketReadService.TryToGetBasketForUserId(request.UserId);

            if (shoppingCart is null)
            {
                return new ShoppingCartResponse(request.UserId);
            }

            return shoppingCart.ToResponse();
        }
    }
}
