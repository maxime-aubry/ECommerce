using Basket.API.Mappers;
using Basket.Application.DTOs;
using Basket.Application.Mappers;
using Basket.Application.Queries;
using Basket.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Basket.API.Endpoints
{
    public class GetBasketEndpoint : Endpoint<GetBasketRequest, ShoppingCartDto>
    {
        private readonly IMediator _mediator;

        public GetBasketEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Get("/api/v1/Basket/{id}");
            AllowAnonymous();
            Summary((EndpointSummary<GetBasketRequest> summary) =>
            {
                summary.Summary = "Get basket for userId";
                summary.Description = "Get basket for userId.";
            });
        }

        public override async Task HandleAsync(GetBasketRequest request, CancellationToken cancellationToken)
        {
            GetBasketByUserIdQuery query = EndpointMapper.ToGetBasketQuery(request);
            ShoppingCartResponse response = await _mediator.Send(query);
            ShoppingCartDto dto = response.ToDto();
            await Send.OkAsync(dto, cancellationToken);
        }
    }
}
