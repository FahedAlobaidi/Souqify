
namespace Souqify.Application.DTOs.Category
{
    // CAT-6: everything the filter sidebar needs, for GET /api/categories/{slug}/filters.
    // A parent category sends an empty Specs list, but still sends Brands and the price range.
    public class CategoryFiltersDto
    {
        public List<SpecFilterGroupDto> Specs { get; set; } = new List<SpecFilterGroupDto>();

        public List<BrandCountDto> Brands { get; set; } = new List<BrandCountDto>();

        public decimal? MinPrice { get; set; }   // null when the category has no active products

        public decimal? MaxPrice { get; set; }
    }
}
