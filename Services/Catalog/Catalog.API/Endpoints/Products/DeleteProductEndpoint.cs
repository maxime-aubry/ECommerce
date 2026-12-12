using Catalog.API.Requests;
using Catalog.Application.Commands;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class DeleteProductEndpoint : Endpoint<DeleteProductRequest>
    {
        private readonly IMediator _mediator;

        public DeleteProductEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Delete("/api/v1/Catalog/{productId}");
            AllowAnonymous();
            Summary((EndpointSummary<DeleteProductRequest> summary) =>
            {
                summary.Summary = "Delete product";
                summary.Description = "Delete an existing product.";
            });
        }

        public override async Task HandleAsync(DeleteProductRequest request, CancellationToken cancellationToken)
        {
            DeleteProductByIdCommand command = new DeleteProductByIdCommand(request.ProductId);
            bool response = await _mediator.Send(command, cancellationToken);

            if (!response)
            {
                await Send.NotFoundAsync(cancellationToken);
                return;
            }

            await Send.NoContentAsync(cancellationToken);
        }
    }
}
