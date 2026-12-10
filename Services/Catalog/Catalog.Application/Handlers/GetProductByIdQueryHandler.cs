using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
    {
        private readonly IProductReadService _productReadService;

        public GetProductByIdQueryHandler(IProductReadService productReadService)
        {
            _productReadService = productReadService;
        }

        public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            Product product = await _productReadService.GetProductAsync(request.Id);
            return product.ToResponse();
        }
    }
}
