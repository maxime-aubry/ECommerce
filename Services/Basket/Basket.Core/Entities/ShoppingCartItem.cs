namespace Basket.Core.Entities
{
    public class ShoppingCartItem
    {
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public required Guid ProductId { get; set; }
        public required string ProductName { get; set; }
        public required string ImageFile { get; set; }
    }
}
