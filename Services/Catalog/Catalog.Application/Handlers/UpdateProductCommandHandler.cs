using Catalog.Application.Commands;
using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductReadService _productReadService;
        private readonly IProductWriteService _productWriteService;
        private readonly IBrandReadService _brandReadService;
        private readonly ITypeReadService _typeReadService;

        public UpdateProductCommandHandler(
            IProductReadService productReadService,
            IProductWriteService productWriteService,
            IBrandReadService brandReadService,
            ITypeReadService typeReadService
            )
        {
            _productReadService = productReadService;
            _productWriteService = productWriteService;
            _brandReadService = brandReadService;
            _typeReadService = typeReadService;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            Product existing = await _productReadService.GetProductAsync(request.Id);
            ProductBrand brand = await _brandReadService.GetBrandAsync(request.BrandId);
            ProductType type = await _typeReadService.GetTypeAsync(request.TypeId);
            Product updatedProduct = request.ToUpdateEntity(existing, brand, type);
            return await _productWriteService.UpdateProductAsync(updatedProduct);
        }
    }
}
