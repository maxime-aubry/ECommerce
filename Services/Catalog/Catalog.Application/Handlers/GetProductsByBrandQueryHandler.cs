using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductsByBrandQueryHandler : IRequestHandler<GetProductsByBrandQuery, IList<ProductResponse>>
    {
        private readonly IProductReadService _productReadService;

        public GetProductsByBrandQueryHandler(IProductReadService productReadService)
        {
            _productReadService = productReadService;
        }

        public async Task<IList<ProductResponse>> Handle(GetProductsByBrandQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Product> products = await _productReadService.GetProductsByBrandAsync(request.BrandName);
            return products.ToResponseList();
        }
    }
}
