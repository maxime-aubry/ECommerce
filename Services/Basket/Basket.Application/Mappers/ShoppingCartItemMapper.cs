using Basket.Application.DTOs;
using Basket.Application.Responses;
using Basket.Core.Entities;

namespace Basket.Application.Mappers
{
    public static class ShoppingCartItemMapper
    {
        public static ShoppingCartItemResponse ToResponse(this ShoppingCartItem entity)
            => new ShoppingCartItemResponse
            {
                Quantity = entity.Quantity,
                ImageFile = entity.ImageFile,
                Price = entity.Price,
                ProductId = entity.ProductId,
                ProductName = entity.ProductName,
            };

        public static ShoppingCartItem ToEntity(this UpsertShoppingCartItemDto dto)
            => new ShoppingCartItem
            {
                ProductId = dto.ProductId,
                ProductName = dto.ProductName,
                Price = dto.Price,
                Quantity = dto.Quantity,
                ImageFile = dto.ImageFile
            };

        public static ShoppingCartItemDto ToDto(this ShoppingCartItemResponse response)
            => new ShoppingCartItemDto(response.ProductId, response.ProductName, response.ImageFile, response.Price, response.Quantity);
    }
}
