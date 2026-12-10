namespace Catalog.API.Requests
{
    public record GetProductRequest
    {
        public required Guid Id { get; set; }
    }
}
