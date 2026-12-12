using Basket.API.Mappers;
using Basket.Application.Commands;
using Basket.Application.DTOs;
using Basket.Application.Mappers;
using Basket.Application.Responses;
using FastEndpoints;
using MediatR;

namespace Basket.API.Endpoints
{
    public class UpsertBasketEndpoint : Endpoint<UpsertBasketRequest, ShoppingCartDto>
    {
        private readonly IMediator _mediator;

        public UpsertBasketEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Post("/api/v1/Basket/{userId}");
            AllowAnonymous();
            Summary((EndpointSummary<UpsertBasketRequest> summary) =>
            {
                summary.Summary = "Upsert basket for userId";
                summary.Description = "Upsert basket for userId.";
            });
        }

        public override async Task HandleAsync(UpsertBasketRequest request, CancellationToken cancellationToken)
        {
            UpsertShoppingCartCommand command = EndpointMapper.ToUpsertBasketCommand(request);
            ShoppingCartResponse response = await _mediator.Send(command);
            ShoppingCartDto dto = response.ToDto();
            await Send.OkAsync(dto, cancellationToken);
        }
    }
}
