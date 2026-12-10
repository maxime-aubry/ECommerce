using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetAllBrandsQueryHandler : IRequestHandler<GetAllBrandsQuery, IList<BrandResponse>>
    {
        private readonly IBrandReadService _brandReadService;

        public GetAllBrandsQueryHandler(IBrandReadService brandReadService)
        {
            _brandReadService = brandReadService;
        }

        public async Task<IList<BrandResponse>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<ProductBrand> brandList = await _brandReadService.GetAllBrandsAsync();
            return brandList.ToResponseList();
        }
    }
}
