using Catalog.Core.Entities;

namespace Catalog.Application.Interfaces
{
    public interface ITypeReadService
    {
        Task<IEnumerable<ProductType>> GetAllTypesAsync();
        Task<ProductType> GetTypeAsync(Guid typeId);
        Task<ProductType?> TryToGetTypeAsync(Guid typeId);
    }
}
