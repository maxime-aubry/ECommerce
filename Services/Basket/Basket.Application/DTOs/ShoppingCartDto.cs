namespace Basket.Application.DTOs
{
    public record ShoppingCartDto
    (
        Guid UserId,
        IList<ShoppingCartItemDto> Items,
        decimal TotalPrice
    );
}
