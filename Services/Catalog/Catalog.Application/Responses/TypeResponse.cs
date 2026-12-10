namespace Catalog.Application.Responses
{
    public record TypeResponse
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
    }
}
