namespace Basket.Application.DTOs
{
    public record ShoppingCartItemDto
    (
        Guid ProductId,
        string ProductName,
        string ImageFile,
        decimal Price,
        int Quatity
    );
}
