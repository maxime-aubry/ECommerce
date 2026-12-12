using Catalog.API.Mappers;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class GetProductsByBrandNameEndpoint : Endpoint<GetProductsByBrandNameRequest, IList<ProductDto>>
    {
        private readonly IMediator _mediator;

        public GetProductsByBrandNameEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Post("/api/v1/Catalog/brand/{brand}");
            AllowAnonymous();
            Summary((EndpointSummary<GetProductsByBrandNameRequest> summary) =>
            {
                summary.Summary = "Get product by brand name";
                summary.Description = "Get product by brand name.";
                summary.ExampleRequest = new GetProductsByBrandNameRequest
                {
                    Brand = "Vessières",
                };
            });
        }

        public override async Task HandleAsync(GetProductsByBrandNameRequest request, CancellationToken cancellationToken)
        {
            GetProductsByBrandQuery query = EndpointMapper.ToGetProductsByBrandNameQuery(request);
            IList<ProductResponse> response = await _mediator.Send(query);
            IList<ProductDto> dtos = response.Select((ProductResponse product) => product.ToDto()).ToList();
            await Send.OkAsync(dtos, cancellationToken);
        }
    }
}
