using Catalog.API.Endpoints.Products;
using Catalog.API.Requests;
using Catalog.Application.Commands;
using Catalog.Application.Queries;
using Shared.Mapper;

namespace Catalog.API.Mappers
{
    public static class EndpointMapper
    {
        public static readonly Mapper<CreateProductRequest, CreateProductCommand> ToCreateProductCommand =
            (CreateProductRequest request) => new CreateProductCommand
            {
                Name = request.Product.Name,
                Summary = request.Product.Summary,
                Description = request.Product.Description,
                ImageFile = request.Product.ImageFile,
                BrandId = request.Product.BrandId,
                TypeId = request.Product.TypeId,
                Price = request.Product.Price,
            };

        public static readonly Mapper<GetProductsByBrandNameRequest, GetProductsByBrandQuery> ToGetProductsByBrandNameQuery =
            (GetProductsByBrandNameRequest request) => new GetProductsByBrandQuery(request.Brand);

        public static readonly Mapper<GetProductRequest, GetProductByIdQuery> ToGetProductQuery =
            (GetProductRequest request) => new GetProductByIdQuery(request.Id);

        public static readonly Mapper<GetProductByNameRequest, GetProductsByNameQuery> ToGetProductByNameQuery =
            (GetProductByNameRequest request) => new GetProductsByNameQuery(request.ProductName);

        public static readonly Mapper<SearchProductsRequest, SearchProductsQuery> ToSearchProductsQuery =
            (SearchProductsRequest request) => new SearchProductsQuery(request.CatalogSpecParams);

        public static readonly Mapper<UpdateProductRequest, UpdateProductCommand> ToUpdateProductCommand =
            (UpdateProductRequest request) => new UpdateProductCommand
            {
                Id = request.Id,
                Name = request.Product.Name,
                Summary = request.Product.Summary,
                Description = request.Product.Description,
                ImageFile = request.Product.ImageFile,
                BrandId = request.Product.BrandId,
                TypeId = request.Product.TypeId,
                Price = request.Product.Price,
            };
    }
}
