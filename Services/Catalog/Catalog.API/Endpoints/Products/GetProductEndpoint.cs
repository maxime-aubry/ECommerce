using Catalog.API.Requests;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Catalog.API.Endpoints.Products
{
    public class GetProductEndpoint : Endpoint<GetProductRequest, ProductDto>
    {
        private readonly IMediator _mediator;

        public GetProductEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Catalog/{id}");
            AllowAnonymous();
            Summary((EndpointSummary<GetProductRequest> summary) =>
            {
                summary.Summary = "Get product by id";
                summary.Description = "Get product by id.";
                summary.ExampleRequest = new GetProductRequest
                {
                    Id = Guid.Parse("41469a7a-2704-40c9-a55f-f5592e94f84f"),
                };
            });
        }

        public override async Task HandleAsync(GetProductRequest request, CancellationToken cancellationToken)
        {
            GetProductByIdQuery query = new GetProductByIdQuery(request.Id);
            ProductResponse response = await _mediator.Send(query, cancellationToken);
            ProductDto dto = response.ToDto();
            await Send.OkAsync(dto, cancellationToken);
        }
    }
}
