using Catalog.Core.Specifications;
using FastEndpoints;

namespace Catalog.API.Requests
{
    public record SearchProductsRequest
    {
        [FromQuery]
        public required CatalogSpecParams CatalogSpecParams { get; set; } = new CatalogSpecParams();
    }
}
