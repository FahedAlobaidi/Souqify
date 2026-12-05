using Souqify.Application.Models;
using Souqify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souqify.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductImage>> GetProductImagesAsync(Guid productId);
        Task<ProductVariant?> GetProductVariantByIdAsync(Guid productId, Guid productVariantId);
        Task<IEnumerable<ProductVariant>> GetListProductVariantsAsync(List<Guid> variantsIds);
        Task<IEnumerable<ProductVariant>> GetVariantsForStockReleaseAsync(List<Guid> variantsIds, CancellationToken cancellationToken);
        Task<ProductImage?> GetProductImageByIdAsync(Guid productId, Guid productImageId);
        Task<Product?> GetProductByIdAsync(Guid productId);
        Task<Product?> GetProductWithSpecValuesAsync(Guid productId);
        Task<decimal> GetProductBasePriceAsync(Guid productId);
        Task<ProductImage?> GetMainImageAsync(Guid productId);
        Task<Product> AddProductAsync(Product product);
        Task<ProductVariant> AddProductVariantAsync(Guid productId, ProductVariant productVariant);
        Task<ProductImage> AddProductImageAsync(Guid productId, ProductImage productImage);
        Task<bool> IsProductExistAsync(Guid id);
        Task<bool> AreAllProductsAnsweredAsync(Guid categoryId, Guid specAttributeId);
        Task<bool> IsProductHasAnswersAsync(Guid productId);
        Task<bool> IsSKUAlreadyExistsAsync(string sku, Guid currentVariantId);
        Task<bool> IsMPNAlreadyExistsAsync(string brand, string manufacturerPartNumber, Guid currentProductId);
        void DeactivateProduct(Product product);
        void DeleteProductImage(ProductImage productImage);
        Task<bool> SaveChangesAsync();

    }
}
