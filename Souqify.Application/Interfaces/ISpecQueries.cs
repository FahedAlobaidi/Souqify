
using Souqify.Application.DTOs.Admin;
using Souqify.Application.DTOs.Specs;
using Souqify.Application.Models;

namespace Souqify.Application.Interfaces
{
    public interface ISpecQueries
    {
        Task<IEnumerable<SpecAttributeDto>> GetAllSpecAttributesAsync();
        Task<IEnumerable<CategoryFormSpecDto>> GetCategoryFormAsync(Guid categoryId);
        Task<ProductSpecsDto?> GetProductSpecsAsync(Guid productId);
        Task<List<SpecOptionCount>> GetSpecOptionCountsAsync(Guid categoryId);
        Task<List<SpecNumberCount>> GetSpecNumberCountsAsync(Guid categoryId);
        Task<List<SpecBoolCount>> GetSpecBoolCountsAsync(Guid categoryId);
    }
}
