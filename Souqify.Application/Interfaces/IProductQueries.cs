using Souqify.Application.DTOs.Admin;
using Souqify.Application.DTOs.Cart;
using Souqify.Application.DTOs.Category;
using Souqify.Application.DTOs.Image;
using Souqify.Application.DTOs.Product;
using Souqify.Application.Models;
using Souqify.Domain;

namespace Souqify.Application.Interfaces
{
    public interface IProductQueries
    {
        Task<PagedList<ProductListDto>> GetAllProductsAsync(ProductQueryParams productQueryParams, List<Guid>? categoryIds, Dictionary<Guid, SpecValue> specValues, List<string> searchTexts);
        Task<ProductDetailDto?> GetProductByIdAsync(Guid productId);
        Task<IEnumerable<CartItemDto>> GetCartItemDetailsByVariantIdsAsync(List<Guid> variantIds);
        Task<decimal?> GetFinalPrice(Guid variantId);
        Task<IEnumerable<ProductListDto>> GetFeaturedProductsAsync();
        Task<IEnumerable<string>> GetBrandsAsync();
        Task<List<BrandCountDto>> GetBrandCountsAsync(List<Guid> categoryIds);
        Task<PriceRange> GetPriceRangeAsync(List<Guid> categoryIds);
        Task<ProductImageDto?> GetProductImagesAsync(Guid productId, Guid imgId);
    }
}
