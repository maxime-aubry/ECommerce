using Catalog.Application.Commands;
using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductResponse>
    {
        private readonly IBrandReadService _brandReadService;
        private readonly ITypeReadService _typeReadService;
        private readonly IProductWriteService _productWriteService;

        public CreateProductCommandHandler(IBrandReadService brandReadService, ITypeReadService typeReadService, IProductWriteService productWriteService)
        {
            _brandReadService = brandReadService;
            _typeReadService = typeReadService;
            _productWriteService = productWriteService;
        }

        public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            ProductBrand brand = await _brandReadService.GetBrandAsync(request.BrandId);
            ProductType type = await _typeReadService.GetTypeAsync(request.TypeId);
            Product productEntity = request.ToEntity(brand, type);
            Product newProduct = await _productWriteService.CreateProductAsync(productEntity);
            return newProduct.ToResponse();
        }
    }
}
