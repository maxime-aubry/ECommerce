using Basket.Application.DTOs;
using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands
{
    public record UpsertShoppingCartCommand(Guid UserId, IList<UpsertShoppingCartItemDto> Items) : IRequest<ShoppingCartResponse>;
}
