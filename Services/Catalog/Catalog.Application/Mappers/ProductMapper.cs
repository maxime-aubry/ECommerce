using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Specifications;

namespace Catalog.Application.Mappers
{
    public static class ProductMapper
    {
        public static ProductResponse ToResponse(this Product product)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(product.Id);

            return new ProductResponse
            {
                Id = (Guid)product.Id,
                Name = product.Name,
                Summary = product.Summary,
                Description = product.Description ?? string.Empty,
                ImageFile = product.ImageFile,
                Price = product.Price,
                Brand = product.Brand,
                Type = product.Type,
                CreatedDate = product.CreatedDate,
            };
        }

        public static Pagination<ProductResponse> ToResponse(this Pagination<Product> pagination)
        {
            ArgumentNullException.ThrowIfNull(pagination);

            return new Pagination<ProductResponse>(
                pagination.PageIndex,
                pagination.PageSize,
                pagination.Count,
                pagination.Data
                    .Select((Product product) => product.ToResponse())
                    .ToList()
                    .AsReadOnly()
                );
        }

        public static IList<ProductResponse> ToResponseList(this IEnumerable<Product> products)
        {
            ArgumentNullException.ThrowIfNull(products);

            return products.Select(product => product.ToResponse()).ToList();
        }

        public static Product ToEntity(this CreateProductCommand command, ProductBrand brand, ProductType type)
            => new Product
            {
                Name = command.Name,
                Summary = command.Summary,
                Description = command.Description,
                ImageFile = command.ImageFile,
                Brand = brand,
                Type = type,
                Price = command.Price,
                CreatedDate = DateTimeOffset.UtcNow,
            };

        public static Product ToUpdateEntity(this UpdateProductCommand command, Product existing, ProductBrand brand, ProductType type)
            => new Product
            {
                Id = existing.Id,
                Name = command.Name,
                Summary = command.Summary,
                Description = command.Description,
                ImageFile = command.ImageFile,
                Brand = brand,
                Type = type,
                Price = command.Price,
                CreatedDate = existing.CreatedDate,
            };

        public static Pagination<ProductDto> ToDto(this Pagination<ProductResponse> pagination)
        {
            ArgumentNullException.ThrowIfNull(pagination);

            return new Pagination<ProductDto>(
                pagination.PageIndex,
                pagination.PageSize,
                pagination.Count,
                pagination.Data
                    .Select((ProductResponse product) => product.ToDto())
                    .ToList()
                    .AsReadOnly()
                );
        }

        public static ProductDto ToDto(this ProductResponse product)
        {
            ArgumentNullException.ThrowIfNull(product.Brand.Id);
            ArgumentNullException.ThrowIfNull(product.Type.Id);

            return new ProductDto
            (
                product.Id,
                product.Name,
                product.Summary,
                product.Description,
                product.ImageFile,
                new BrandDto((Guid)product.Brand.Id, product.Brand.Name),
                new TypeDto((Guid)product.Type.Id, product.Type.Name),
                product.Price,
                DateTimeOffset.UtcNow
            );
        }

        public static CreateProductCommand ToCommand(this CreateProductDto dto)
            => new CreateProductCommand
            {
                Name = dto.Name,
                Summary = dto.Summary,
                Description = dto.Description,
                ImageFile = dto.ImageFile,
                BrandId = dto.BrandId,
                TypeId = dto.TypeId,
                Price = dto.Price,
            };

        public static UpdateProductCommand ToCommand(this UpdateProductDto dto, Guid id)
            => new UpdateProductCommand
            {
                Id = id,
                Name = dto.Name,
                Summary = dto.Summary,
                Description = dto.Description,
                ImageFile = dto.ImageFile,
                BrandId = dto.BrandId,
                TypeId = dto.TypeId,
                Price = dto.Price,
            };
    }
}
