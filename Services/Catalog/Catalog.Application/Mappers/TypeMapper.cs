using Catalog.Application.DTOs;
using Catalog.Application.Responses;
using Catalog.Core.Entities;

namespace Catalog.Application.Mappers
{
    public static class TypeMapper
    {
        public static TypeResponse ToResponse(this ProductType type)
        {
            ArgumentNullException.ThrowIfNull(type.Id);

            return new TypeResponse
            {
                Id = (Guid)type.Id,
                Name = type.Name
            };
        }

        public static IList<TypeResponse> ToResponseList(this IEnumerable<ProductType> types)
            => types.Select((ProductType type) => type.ToResponse()).ToList();

        public static TypeDto ToDto(this TypeResponse brand)
            => new TypeDto(brand.Id, brand.Name);
    }
}
