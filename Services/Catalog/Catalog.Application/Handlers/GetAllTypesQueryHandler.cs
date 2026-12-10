using Catalog.Application.Interfaces;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetAllTypesQueryHandler : IRequestHandler<GetAllTypesQuery, IList<TypeResponse>>
    {
        private readonly ITypeReadService _typeReadService;

        public GetAllTypesQueryHandler(ITypeReadService typeReadService)
        {
            _typeReadService = typeReadService;
        }

        public async Task<IList<TypeResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<ProductType> typeList = await _typeReadService.GetAllTypesAsync();
            return typeList.ToResponseList();
        }
    }
}
