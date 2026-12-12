using Catalog.API.Mappers;
using Catalog.API.Requests;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class GetProductByNameEndpoint : Endpoint<GetProductByNameRequest, IList<ProductDto>>
    {
        private readonly IMediator _mediator;

        public GetProductByNameEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Catalog/productName/{productName}");
            AllowAnonymous();
            Summary((EndpointSummary<GetProductByNameRequest> summary) =>
            {
                summary.Summary = "Get product by name";
                summary.Description = "Get product by name";
                summary.ExampleRequest = new GetProductByNameRequest
                {
                    ProductName = "Eremorange",
                };
            });
        }

        public override async Task HandleAsync(GetProductByNameRequest request, CancellationToken cancellationToken)
        {
            GetProductsByNameQuery query = EndpointMapper.ToGetProductByNameQuery(request);
            IList<ProductResponse> response = await _mediator.Send(query, cancellationToken);

            if (response == null || !response.Any())
            {
                await Send.NotFoundAsync(cancellationToken);
                return;
            }

            IList<ProductDto> dtos = response.Select((ProductResponse response) => response.ToDto()).ToList();
            await Send.OkAsync(dtos, cancellationToken);
        }
    }
}
