using Basket.API.Endpoints;
using Basket.Application.Commands;
using Basket.Application.Queries;
using Shared.Mapper;

namespace Basket.API.Mappers
{
    public static class EndpointMapper
    {
        public static readonly Mapper<DeleteBasketRequest, DeleteBasketByUserIdCommand> ToDeleteBasketCommand =
            (DeleteBasketRequest request) => new DeleteBasketByUserIdCommand(request.UserId);
        public static readonly Mapper<UpsertBasketRequest, UpsertShoppingCartCommand> ToUpsertBasketCommand =
            (UpsertBasketRequest request) => new UpsertShoppingCartCommand(request.UserId, request.Items);
        public static readonly Mapper<GetBasketRequest, GetBasketByUserIdQuery> ToGetBasketQuery =
            (GetBasketRequest request) => new GetBasketByUserIdQuery(request.Id);
    }
}
