namespace Basket.API.Endpoints
{
    public record DeleteBasketRequest
    {
        public Guid UserId { get; set; }
    }
}
