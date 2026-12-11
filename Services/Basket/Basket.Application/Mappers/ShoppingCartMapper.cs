using Basket.Application.Commands;
using Basket.Application.DTOs;
using Basket.Application.Responses;
using Basket.Core.Entities;

namespace Basket.Application.Mappers
{
    public static class ShoppingCartMapper
    {
        public static ShoppingCartResponse ToResponse(this ShoppingCart shoppingCart)
        {
            return new ShoppingCartResponse
            {
                UserId = shoppingCart.UserId,
                Items = shoppingCart.Items.Select((ShoppingCartItem item) => item.ToResponse()).ToList(),
            };
        }

        //public static readonly Func<ShoppingCart, ShoppingCartResponse> MapCard =
        //    (ShoppingCart shoppingCart) => new ShoppingCartResponse
        //    {
        //        UserId = shoppingCart.UserId,
        //        Items = shoppingCart.Items.Select((ShoppingCartItem item) => new ShoppingCartItemResponse
        //        {
        //            Quantity = item.Quantity,
        //            ImageFile = item.ImageFile,
        //            Price = item.Price,
        //            ProductId = item.ProductId,
        //            ProductName = item.ProductName,
        //        }).ToList(),
        //    };

        public static ShoppingCart ToEntity(this UpsertShoppingCartCommand command)
            => new ShoppingCart
            {
                UserId = command.UserId,
                Items = command.Items.Select((UpsertShoppingCartItemDto item) => item.ToEntity()).ToList(),
            };

        public static ShoppingCartDto ToDto(this ShoppingCartResponse response)
            => new ShoppingCartDto
            (
                response.UserId,
                response.Items.Select((ShoppingCartItemResponse item) => item.ToDto()).ToList(),
                response.TotalPrice
            );
    }
}
