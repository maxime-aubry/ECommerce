using Catalog.Application.Commands;
using Catalog.Application.Interfaces;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class DeleteProductByIdCommandHandler : IRequestHandler<DeleteProductByIdCommand, bool>
    {
        private readonly IProductWriteService _productWriteService;

        public DeleteProductByIdCommandHandler(IProductWriteService productWriteService)
        {
            _productWriteService = productWriteService;
        }

        public async Task<bool> Handle(DeleteProductByIdCommand request, CancellationToken cancellationToken)
        {
            return await _productWriteService.DeleteProductAsync(request.Id);
        }
    }
}
