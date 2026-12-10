using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Types
{
    public class GetAllTypesEndpoint : EndpointWithoutRequest
    {
        private readonly IMediator _mediator;

        public GetAllTypesEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Catalog/GetAllTypes");
            AllowAnonymous();
            Summary((EndpointSummary<EmptyRequest> summary) =>
            {
                summary.Summary = "Get all product types";
                summary.Description = "Get a list of all product types.";
            });
        }

        public override async Task HandleAsync(CancellationToken cancellationToken)
        {
            GetAllTypesQuery query = new GetAllTypesQuery();
            IList<TypeResponse> response = await _mediator.Send(query);
            IList<TypeDto> dtos = response.Select((TypeResponse item) => item.ToDto()).ToList();
            await Send.OkAsync(dtos);
        }
    }
}
