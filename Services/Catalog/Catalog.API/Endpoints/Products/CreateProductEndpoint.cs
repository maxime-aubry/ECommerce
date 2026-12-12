using Catalog.API.Mappers;
using Catalog.API.Requests;
using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class CreateProductEndpoint : Endpoint<CreateProductRequest, ProductDto>
    {
        private readonly IMediator _mediator;

        public CreateProductEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Post("/api/v1/Catalog");
            AllowAnonymous();
            Summary((EndpointSummary<CreateProductRequest> summary) =>
            {
                summary.Summary = "Create product";
                summary.Description = "Create a new product.";
            });
        }

        public override async Task HandleAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            CreateProductCommand command = EndpointMapper.ToCreateProductCommand(request);
            ProductResponse response = await _mediator.Send(command, cancellationToken);
            ProductDto dto = response.ToDto();
            await Send.OkAsync(dto, cancellationToken);
        }
    }
}
