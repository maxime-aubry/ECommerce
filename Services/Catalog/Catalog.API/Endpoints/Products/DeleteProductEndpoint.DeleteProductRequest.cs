namespace Catalog.API.Requests
{
    public record DeleteProductRequest
    {
        public required Guid Id { get; set; }
    }
}
