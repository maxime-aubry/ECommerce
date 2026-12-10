using Catalog.Application.DTOs;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Specifications;

namespace Catalog.Application.Mappers
{
    public static class BrandMapper
    {
        public static BrandResponse ToResponse(this ProductBrand brand)
        {
            ArgumentNullException.ThrowIfNull(brand.Id);

            return new BrandResponse
            {
                Id = (Guid)brand.Id,
                Name = brand.Name
            };
        }

        public static IList<BrandResponse> ToResponseList(this IEnumerable<ProductBrand> brands)
            => brands.Select((ProductBrand brand) => brand.ToResponse()).ToList();

        public static BrandDto ToDto(this BrandResponse brand)
            => new BrandDto(brand.Id, brand.Name);
    }
}
