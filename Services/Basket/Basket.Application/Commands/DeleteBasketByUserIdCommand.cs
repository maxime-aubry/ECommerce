using MediatR;

namespace Basket.Application.Commands
{
    public record DeleteBasketByUserIdCommand(Guid UserId) : IRequest<Unit>;
}
