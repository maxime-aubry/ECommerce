using Basket.API.Mappers;
using Basket.Application.Commands;
using FastEndpoints;
using MediatR;

namespace Basket.API.Endpoints
{
    public class DeleteBasketEndpoint : Endpoint<DeleteBasketRequest, Unit>
    {
        private readonly IMediator _mediator;

        public DeleteBasketEndpoint(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override void Configure()
        {
            Delete("/api/v1/Basket/{id}");
            AllowAnonymous();
            Summary((EndpointSummary<DeleteBasketRequest> summary) =>
            {
                summary.Summary = "Delete basket for userId";
                summary.Description = "Delete basket for userId.";
            });
        }

        public override async Task HandleAsync(DeleteBasketRequest request, CancellationToken cancellationToken)
        {
            DeleteBasketByUserIdCommand command = EndpointMapper.ToDeleteBasketCommand(request);
            await _mediator.Send(command);
            await Send.OkAsync();
        }
    }
}
