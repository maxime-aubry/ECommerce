namespace Catalog.API.Requests
{
    public record GetProductByNameRequest
    {
        public required string ProductName { get; set; }
    }
}
