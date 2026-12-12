using Catalog.API.Binding;
using Catalog.API.Mappers;
using Catalog.API.Requests;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Specifications;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class SearchProductsEndpoint : Endpoint<SearchProductsRequest, Pagination<ProductDto>>
    {
        private readonly IMediator _mediator;

        public SearchProductsEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Catalog");
            AllowAnonymous();
            RequestBinder(new NullableQueryRequestBinder<SearchProductsRequest>(
                nameof(CatalogSpecParams.BrandId),
                nameof(CatalogSpecParams.TypeId)));
            Summary((EndpointSummary<SearchProductsRequest> summary) =>
            {
                summary.Summary = "Search products";
                summary.Description = "Search products from form data.";
                summary.ExampleRequest = new SearchProductsRequest
                {
                    CatalogSpecParams = new CatalogSpecParams
                    {
                        PageIndex = 1,
                        PageSize = 20,
                        Search = "satsuma",
                        Sort = "Summary",
                        BrandId = Guid.Parse("274b110c-402b-4d4c-a907-6d1a44b3702b"),
                        TypeId = Guid.Parse("196b8487-0b1a-484f-bd3d-36735faaa723"),
                    },
                };
            });
        }

        public override async Task HandleAsync(SearchProductsRequest request, CancellationToken cancellationToken)
        {
            SearchProductsQuery query = EndpointMapper.ToSearchProductsQuery(request);
            Pagination<ProductResponse> response = await _mediator.Send(query, cancellationToken);
            Pagination<ProductDto> dto = response.ToDto();
            await Send.OkAsync(dto, cancellationToken);
        }
    }
}
