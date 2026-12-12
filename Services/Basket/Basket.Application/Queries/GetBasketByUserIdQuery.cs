using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Queries
{
    public record GetBasketByUserIdQuery(Guid UserId) : IRequest<ShoppingCartResponse>;
}
