namespace Catalog.Application.DTOs
{
    public record ProductDto
    (
        Guid Id,
        string Name,
        string Summary,
        string Description,
        string ImageFile,
        BrandDto Brand,
        TypeDto Type,
        decimal Price,
        DateTimeOffset CreatedDate
    );
}
