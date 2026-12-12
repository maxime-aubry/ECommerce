namespace Basket.API.Endpoints
{
    public record GetBasketRequest
    {
        public required Guid Id { get; set; }
    }
}
