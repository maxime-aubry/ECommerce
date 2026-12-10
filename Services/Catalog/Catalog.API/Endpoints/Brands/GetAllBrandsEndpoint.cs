using Catalog.API.Requests;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Brands
{
    public class GetAllBrandsEndpoint : EndpointWithoutRequest
    {
        private readonly IMediator _mediator;

        public GetAllBrandsEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Catalog/GetAllBrands");
            AllowAnonymous();
            Summary((EndpointSummary<EmptyRequest> summary) =>
            {
                summary.Summary = "Get all brands";
                summary.Description = "Get a list of all brands.";
            });
        }

        public override async Task HandleAsync(CancellationToken cancellationToken)
        {
            GetAllBrandsQuery query = new GetAllBrandsQuery();
            IList<BrandResponse> response = await _mediator.Send(query);
            IList<BrandDto> dtos = response.Select((BrandResponse item) => item.ToDto()).ToList();
            await Send.OkAsync(dtos);
        }
    }
}
