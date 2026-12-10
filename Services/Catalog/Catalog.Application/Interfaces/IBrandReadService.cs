using Catalog.Core.Entities;

namespace Catalog.Application.Interfaces
{
    public interface IBrandReadService
    {
        Task<IEnumerable<ProductBrand>> GetAllBrandsAsync();
        Task<ProductBrand> GetBrandAsync(Guid brandId);
        Task<ProductBrand?> TryToGetBrandAsync(Guid brandId);
    }
}
