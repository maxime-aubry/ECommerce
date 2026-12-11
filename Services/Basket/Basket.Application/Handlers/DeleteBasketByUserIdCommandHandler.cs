using Basket.Application.Commands;
using Basket.Application.Interfaces;
using MediatR;

namespace Basket.Application.Handlers
{
    public class DeleteBasketByUserIdCommandHandler : IRequestHandler<DeleteBasketByUserIdCommand, Unit>
    {
        private readonly IBasketWriteService _basketWriteService;

        public DeleteBasketByUserIdCommandHandler(IBasketWriteService basketWriteService)
        {
            _basketWriteService = basketWriteService;
        }

        public async Task<Unit> Handle(DeleteBasketByUserIdCommand request, CancellationToken cancellationToken)
        {
            await _basketWriteService.DeleteByUserIdAsync(request.UserId);
            return Unit.Value;
        }
    }
}
