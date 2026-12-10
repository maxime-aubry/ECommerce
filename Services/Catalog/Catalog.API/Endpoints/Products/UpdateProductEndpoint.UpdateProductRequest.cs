using Catalog.Application.DTOs;
using FastEndpoints;

namespace Catalog.API.Requests
{
    public record UpdateProductRequest
    {
        public required Guid Id { get; set; }

        [FromBody]
        public required UpdateProductDto Product { get; set; }
    }
}
