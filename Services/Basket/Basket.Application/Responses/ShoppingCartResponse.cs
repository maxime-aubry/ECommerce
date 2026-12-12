namespace Basket.Application.Responses
{
    public record ShoppingCartResponse
    {
        public Guid UserId { get; init; }
        public IList<ShoppingCartItemResponse> Items { get; init; }

        public ShoppingCartResponse()
        {
            UserId = Guid.Empty;
            Items = new List<ShoppingCartItemResponse>();
        }

        public ShoppingCartResponse(Guid userId)
            : this(userId, new List<ShoppingCartItemResponse>())
        {

        }

        public ShoppingCartResponse(Guid userId, IList<ShoppingCartItemResponse> items)
        {
            UserId = userId;
            Items = items ?? new List<ShoppingCartItemResponse>();
        }

        public decimal TotalPrice => Items.Sum((ShoppingCartItemResponse item) => item.Price * item.Quantity);
    }
}
