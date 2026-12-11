using Basket.Application.DTOs;
using FastEndpoints;

namespace Basket.API.Endpoints
{
    public record UpsertBasketRequest
    {
        public Guid UserId { get; set; }

        [FromBody]
        public required IList<UpsertShoppingCartItemDto> Items { get; set; }
    }
}
