using Catalog.API.Mappers;
using Catalog.API.Requests;
using Catalog.Application.Commands;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class UpdateProductEndpoint : Endpoint<UpdateProductRequest>
    {
        private readonly IMediator _mediator;

        public UpdateProductEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Put("/api/v1/Catalog/{id}");
            AllowAnonymous();
            Summary((EndpointSummary<UpdateProductRequest> summary) =>
            {
                summary.Summary = "Update product";
                summary.Description = "Update an existing product.";
            });
        }

        public override async Task HandleAsync(UpdateProductRequest request, CancellationToken cancellationToken)
        {
            UpdateProductCommand command = EndpointMapper.ToUpdateProductCommand(request);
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
