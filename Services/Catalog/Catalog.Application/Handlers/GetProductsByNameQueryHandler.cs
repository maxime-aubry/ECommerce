using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductsByNameQueryHandler : IRequestHandler<GetProductsByNameQuery, IList<ProductResponse>>
    {
        private readonly IProductReadService _productReadService;

        public GetProductsByNameQueryHandler(IProductReadService productReadService)
        {
            _productReadService = productReadService;
        }

        public async Task<IList<ProductResponse>> Handle(GetProductsByNameQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Product> productList = await _productReadService.GetProductsByNameAsync(request.Name);
            return productList.ToResponseList();
        }
    }
}
