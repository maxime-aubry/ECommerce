namespace Basket.Application.Responses
{
    public record ShoppingCartItemResponse
    {
        public int Quantity { get; init; }
        public required string ImageFile { get; init; }
        public decimal Price { get; init; }
        public Guid ProductId { get; set; }
        public required string ProductName { get; set; }
    }
}
