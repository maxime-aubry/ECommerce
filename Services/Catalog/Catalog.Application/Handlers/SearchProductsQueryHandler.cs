using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Specifications;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class SearchProductsQueryHandler : IRequestHandler<SearchProductsQuery, Pagination<ProductResponse>>
    {
        private readonly IProductReadService _productReadService;

        public SearchProductsQueryHandler(IProductReadService productReadService)
        {
            _productReadService = productReadService;
        }

        public async Task<Pagination<ProductResponse>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        {
            Pagination<Product> productList = await _productReadService.SearchProductsAsync(request.CatalogSpecParams);
            Pagination<ProductResponse> productResponseList = productList.ToResponse();
            return productResponseList;
        }
    }
}
