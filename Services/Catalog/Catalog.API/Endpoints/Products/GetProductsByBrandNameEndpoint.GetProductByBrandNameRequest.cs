namespace Catalog.API.Endpoints.Products
{
    public record GetProductsByBrandNameRequest
	{
        public required string Brand { get; set; }
    }
}
