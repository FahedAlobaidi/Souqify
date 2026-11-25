
using Souqify.Application.DTOs.Admin;
using Souqify.Application.DTOs.Specs;

namespace Souqify.Application.Interfaces
{
    public interface ISpecQueries
    {
        Task<IEnumerable<SpecAttributeDto>> GetAllSpecAttributesAsync();
        Task<IEnumerable<CategoryFormSpecDto>> GetCategoryFormAsync(Guid categoryId);
        Task<List<Guid>> GetSpecAttributeIdsByKeys(List<string> keys);
        Task<List<Guid>> GetSpecOptionIdsBySlugs(List<string> slugs);
        Task<ProductSpecsDto?> GetProductSpecsAsync(Guid productId);
    }
}
