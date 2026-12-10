using Catalog.Application.DTOs;
using FastEndpoints;

namespace Catalog.API.Requests
{
    public record CreateProductRequest
    {
        [FromBody]
        public required CreateProductDto Product { get; set; }
    }
}
