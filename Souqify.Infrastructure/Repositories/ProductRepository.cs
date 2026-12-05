using Microsoft.EntityFrameworkCore;
using Souqify.Application.Interfaces;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly SouqifyDbContext _souqifyDbContext;

        public ProductRepository(SouqifyDbContext souqifyDbContext)
        {
            _souqifyDbContext = souqifyDbContext;
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            await _souqifyDbContext.Products.AddAsync(product); 
            return product;
        }

        public async Task<ProductImage> AddProductImageAsync(Guid productId, ProductImage productImage)
        {
            productImage.ProductId = productId;//connect product image to product

            await _souqifyDbContext.ProductImages.AddAsync(productImage);

            return productImage;
        }

        public async Task<ProductVariant> AddProductVariantAsync(Guid productId, ProductVariant productVariant)
        {
            productVariant.ProductId = productId;

            await _souqifyDbContext.ProductVariants.AddAsync(productVariant);

            return productVariant;
        }

        public void DeactivateProduct(Product product)
        {
            product.IsActive = false;
        }

        public void DeleteProductImage(ProductImage productImage)
        {
             _souqifyDbContext.ProductImages.Remove(productImage);

        }

        public async Task<Product?> GetProductByIdAsync(Guid productId)
        {
            return await _souqifyDbContext.Products.Where(p=>p.Id==productId).Include(p=>p.Variants).Include(p=>p.ProductImages).Include(p=>p.Category).AsSplitQuery().FirstOrDefaultAsync();
        }

        // CAT-4: the specs PUT. Tracked (no AsNoTracking), because the old answers get removed and new ones added through SpecValues.
        public async Task<Product?> GetProductWithSpecValuesAsync(Guid productId)
        {
            return await _souqifyDbContext.Products.Where(p => p.Id == productId).Include(p => p.SpecValues).FirstOrDefaultAsync();
        }

        public async Task<ProductImage?> GetProductImageByIdAsync(Guid productId, Guid productImageId)
        {
            return await _souqifyDbContext.ProductImages.FirstOrDefaultAsync(pi=>pi.Id==productImageId && pi.ProductId==productId);
        }

        public async Task<ProductVariant?> GetProductVariantByIdAsync(Guid productId, Guid productVariantId)
        {
            return await _souqifyDbContext.ProductVariants.FirstOrDefaultAsync(pv=>pv.Id==productVariantId && pv.ProductId==productId);

        }

        public async Task<IEnumerable<ProductVariant>> GetListProductVariantsAsync(List<Guid> variantsIds)
        {
            return await _souqifyDbContext.ProductVariants.Where(pv => pv.IsActive && pv.Product.IsActive && variantsIds.Contains(pv.Id)).ToListAsync();
        }

        //no IsActive filter on purpose: a hidden product still owns its stock, so reserved stock must go back to it
        public async Task<IEnumerable<ProductVariant>> GetVariantsForStockReleaseAsync(List<Guid> variantsIds, CancellationToken cancellationToken)
        {
            return await _souqifyDbContext.ProductVariants.Where(pv => variantsIds.Contains(pv.Id)).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ProductImage>> GetProductImagesAsync(Guid productId)
        {
            return await _souqifyDbContext.ProductImages.Where(pi => pi.ProductId == productId).ToListAsync();
        }

        public async Task<bool> IsProductExistAsync(Guid id)
        {
            return await _souqifyDbContext.Products.AnyAsync(p => p.Id == id);
        }

        // CAT-4 AC 6: does every product in this category have an answer for this question? A category with no products gives true.
        // The Where picks the rows first; AllAsync only asks about those rows.
        public async Task<bool> AreAllProductsAnsweredAsync(Guid categoryId, Guid specAttributeId)
        {
            return await _souqifyDbContext.Products.Where(p => p.CategoryId == categoryId).AllAsync(p => p.SpecValues.Any(sv => sv.SpecAttributeId == specAttributeId));
        }

        public async Task<bool> IsProductHasAnswersAsync(Guid productId)
        {
            return await _souqifyDbContext.Products.AnyAsync(p => p.Id == productId && (p.SpecValues.Any()));
        }

        public async Task<bool> IsMPNAlreadyExistsAsync(string brand,string manufacturerPartNumber, Guid currentProductId)
        {
            return await _souqifyDbContext.Products.AnyAsync(p => p.ManufacturerPartNumber == manufacturerPartNumber && p.Brand == brand && p.Id != currentProductId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _souqifyDbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> IsSKUAlreadyExistsAsync(string sku,Guid currentVariantId)
        {
            return await _souqifyDbContext.ProductVariants.AnyAsync(pv => pv.SKU == sku && pv.Id!= currentVariantId);
        }

        public async Task<decimal> GetProductBasePriceAsync(Guid productId)
        {
            //i used selcet to protect me bcs if the product null then the select return 0
            return await _souqifyDbContext.Products.Where(p => p.Id == productId).Select(p=>p.BasePrice).FirstOrDefaultAsync();
        }

        public async Task<ProductImage?> GetMainImageAsync(Guid productId)
        {
            return await _souqifyDbContext.ProductImages.Where(pi => pi.IsMain && pi.ProductId==productId).FirstOrDefaultAsync();
        }

       
    }
}
