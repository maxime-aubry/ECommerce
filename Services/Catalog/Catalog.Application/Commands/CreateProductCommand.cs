using Catalog.Application.Responses;
using MediatR;

namespace Catalog.Application.Commands
{
    public record CreateProductCommand : IRequest<ProductResponse>
    {
        public required string Name { get; init; }
        public required string Summary { get; init; }
        public required string Description { get; init; }
        public required string ImageFile { get; init; }
        public required Guid BrandId { get; init; }
        public required Guid TypeId { get; init; }
        public decimal Price { get; init; }
    }
}
