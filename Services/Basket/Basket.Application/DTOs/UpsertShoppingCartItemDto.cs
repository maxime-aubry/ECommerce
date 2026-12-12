namespace Basket.Application.DTOs
{
    public record class UpsertShoppingCartItemDto
    (
        Guid ProductId,
        string ProductName,
        string ImageFile,
        decimal Price,
        int Quantity
    );
}
