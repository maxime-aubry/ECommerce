namespace Catalog.API.Requests
{
    public record DeleteProductRequest
    {
        public required Guid ProductId { get; set; }
    }
}
