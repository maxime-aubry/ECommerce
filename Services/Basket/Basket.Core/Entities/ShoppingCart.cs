namespace Basket.Core.Entities
{
    public class ShoppingCart
    {
        public required Guid UserId { get; set; }
        public IList<ShoppingCartItem> Items { get; set; } = new List<ShoppingCartItem>();

        public ShoppingCart()
        {
            
        }

        public ShoppingCart(Guid userId)
        {
            UserId = userId;
        }
    }
}
