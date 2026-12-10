namespace Catalog.Application.Responses
{
    public record BrandResponse
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
