using AutoMapper;
using Souqify.Application.DTOs.Admin;
using Souqify.Application.DTOs.Category;
using Souqify.Application.DTOs.Image;
using Souqify.Application.DTOs.Product;
using Souqify.Application.DTOs.Variant;
using Souqify.Application.Exceptions;
using Souqify.Application.Helpers;
using Souqify.Application.Interfaces;
using Souqify.Application.Models;
using Souqify.Domain.Entities;
using Souqify.Domain.Entities.Enums;
using System.Globalization;
using System.Reflection.Metadata;


namespace Souqify.Application.Services
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _productRepository;
        private readonly ICategoryQueries _categoryQueries;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductQueries _productQueries;
        private readonly IAdminProductQueries _adminProductQueries;
        private readonly ISpecQueries _specQueries;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository,ICategoryQueries categoryQueries,ICategoryRepository categoryRepository,IAdminProductQueries adminProductQueries,ISpecQueries specQueries,IMapper mapper,IProductQueries productQueries)
        {
            _productRepository = productRepository;
            _categoryQueries = categoryQueries;
            _categoryRepository = categoryRepository;
            _productQueries = productQueries;
            _adminProductQueries = adminProductQueries;
            _specQueries = specQueries;
            _mapper = mapper;
        }

        public async Task<ProductImageDto> AddImageAsync(Guid productId, CreateImageDto createImageDto)
        {
            if(!await _productRepository.IsProductExistAsync(productId))
            {
                throw new NotFoundException($"product with id {productId} not found");
            }

            if (createImageDto.IsMain)
            {
                var mainImg = await _productRepository.GetMainImageAsync(productId);

                if (mainImg != null)
                {
                    mainImg.IsMain = false; 
                }
            }

            var productImgEnt = _mapper.Map<ProductImage>(createImageDto);

            var productEnt = await _productRepository.AddProductImageAsync(productId, productImgEnt);

            await _productRepository.SaveChangesAsync();

            return await _productQueries.GetProductImagesAsync(productId, productImgEnt.Id) ?? throw new InvalidOperationException("Failed to retrieve image after creation");
        }

        public async Task<AdminVariantDto> AddVariantAsync(Guid productId, CreateVariantDto createVariantDto)
        {
            if (!await _productRepository.IsProductExistAsync(productId))
            {
                throw new NotFoundException($"product with id {productId} not found");
            }

            if (await _productRepository.IsSKUAlreadyExistsAsync(createVariantDto.SKU, Guid.Empty))
            {
                throw new BadRequestException("SKU is not unique");
            }

            var basePrice = await _productRepository.GetProductBasePriceAsync(productId);

            if(basePrice+createVariantDto.PriceAdjustment <= 0)
            {
                throw new BadRequestException("final price must be more than 0");
            }

            var variantEnt = _mapper.Map<ProductVariant>(createVariantDto);

            variantEnt = await _productRepository.AddProductVariantAsync(productId, variantEnt);

            await _productRepository.SaveChangesAsync();

            return await _adminProductQueries.GetAdminVariantByIdAsync(productId, variantEnt.Id) ?? throw new Exception("Failed to retrieve variant after creation");
        }

        public async Task<AdminProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            //i added this to check for duplicated SKU in the created productDto variants
            var hashedVariantsSku = new HashSet<string>();

            var hasChildren=await _categoryRepository.CategoryHasChildrenAsync(createProductDto.CategoryId)
                ?? throw new BadRequestException("Wrong category id, there is no category with this id");

            if (hasChildren)
                throw new BadRequestException("Choose a last-level category, such as Graphic Cards");

            if(createProductDto.ManufacturerPartNumber != null)
            {
                var duplicated= await _productRepository.IsMPNAlreadyExistsAsync(createProductDto.Brand,createProductDto.ManufacturerPartNumber, Guid.Empty);

                if (duplicated)
                    throw new ConflictException($"The MPN {createProductDto.ManufacturerPartNumber} is already existed for this brand {createProductDto.Brand}");
            }

            foreach (var item in createProductDto.Variants)
            {
                if (!hashedVariantsSku.Add(item.SKU))
                    throw new BadRequestException("there are duplicated SKU");

                if (createProductDto.BasePrice + item.PriceAdjustment <= 0)
                    throw new BadRequestException("final price must be more than 0");//change this code bcs its slow

                if (await _productRepository.IsSKUAlreadyExistsAsync(item.SKU,Guid.Empty))
                    throw new BadRequestException("SKU is not unique");
            }

            var productEnt = _mapper.Map<Product>(createProductDto);

            productEnt.Id = Guid.NewGuid();

            await _productRepository.AddProductAsync(productEnt);

            await _productRepository.SaveChangesAsync();

            return await _adminProductQueries.GetAdminProductByIdAsync(productEnt.Id) ?? throw new InvalidOperationException("Failed to retrieve product after creation");
        }

        public async Task<IEnumerable<string>> GetBrandAsync()
        {
            return await _productQueries.GetBrandsAsync();
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            return await _categoryQueries.GetAllCategoriesAsync();
        }

        public async Task<IEnumerable<ProductListDto>> GetFeaturedProductsAsync()
        {
            var featuredProducts = await _productQueries.GetFeaturedProductsAsync();

            foreach (var product in featuredProducts)
            {
                if (product.CompareAtPrice == null)
                    continue;

                product.DiscountPercentage = DiscountHelper.DiscountPercent(product.CompareAtPrice.Value, product.BasePrice);
            }

            return featuredProducts;
        }

        public async Task<IEnumerable<LowStockDto>> GetLowStockVariantsAsync()
        {
            return await _adminProductQueries.GetLowStockVariantsAsync();
        }

        public async Task<ProductDetailDto?> GetProductByIdAsync(Guid id)
        {
            var productDto = await _productQueries.GetProductByIdAsync(id);

            if(productDto == null)
                return null;

            if (productDto.CompareAtPrice != null)
            {
                productDto.DiscountPercentage = DiscountHelper.DiscountPercent(productDto.CompareAtPrice.Value, productDto.BasePrice);
            }

            return productDto;
        }

        public async Task<PagedList<ProductListDto>> GetProductsAsync(ProductQueryParams productQueryParams)
        {
            List<Guid> categoryIds = new();
            Dictionary<Guid, SpecValue> specFilterDict = new();

            if (!string.IsNullOrWhiteSpace(productQueryParams.Category))
            {
                categoryIds = await GetCategoryAndDescendantIdsAsync(productQueryParams.Category);
            }
            if (productQueryParams.SpecFilters != null && productQueryParams.SpecFilters.Count > 0)
            {
                if (categoryIds.Count == 0)
                    throw new BadRequestException("Spec filters need a category, for example category=graphic-cards.");

                if(categoryIds.Count >1)
                    throw new BadRequestException($"'{productQueryParams.Category}' is a parent category. Spec filters only work on a last-level category, like graphic-cards.");


                specFilterDict = await GetSpecFilterValuesAsync(categoryIds[0], productQueryParams.SpecFilters);
            }

            var searchedWords = SearchHelper.GetSearchTerms(productQueryParams.Search);

            var pagedProducts = await _productQueries.GetAllProductsAsync(productQueryParams, categoryIds, specFilterDict, searchedWords);

            foreach(var product in pagedProducts.Items)
            {
                if (product.CompareAtPrice == null)
                    continue;

                product.DiscountPercentage = DiscountHelper.DiscountPercent(product.CompareAtPrice.Value, product.BasePrice);
            }

            return pagedProducts;
        }

        // CAT-5: checks every spec filter against this category's form and turns its text into Ids and numbers.
        // A key that isn't on the form, isn't filterable, or a value that doesn't fit the question's DataType is a 400.
        private async Task<Dictionary<Guid, SpecValue>> GetSpecFilterValuesAsync(Guid categoryId, List<SpecFilter> specFilters)
        {
            var categoryForm = await _specQueries.GetCategoryFormAsync(categoryId);

            var categoryFormDict = categoryForm.ToDictionary(cf => cf.Key);

            Dictionary<Guid, SpecValue> specValueDict = new();

            foreach (var specFilter in specFilters)
            {
                // The key must be a question on this category's form, and the admin must have made it filterable.
                if (!categoryFormDict.TryGetValue(specFilter.Key, out var categorySpecForm))
                    throw new BadRequestException($"'{specFilter.Key}' is not a filter for this category.");

                if (!categorySpecForm.IsFilterable)
                    throw new BadRequestException($"'{specFilter.Key}' can't be used as a filter.");

                // A new SpecValue for every filter, so each dictionary entry holds only its own values.
                SpecValue specValue = new();

                // The question's DataType decides what the text in Values means.
                switch (categorySpecForm.DataType)
                {
                    case SpecDataType.Option:
                    case SpecDataType.MultiOption:
                        if (specFilter.Min.HasValue || specFilter.Max.HasValue)
                            throw new BadRequestException($"'{specFilter.Key}' is a choice question, so it can't have a min or a max.");

                        if (specFilter.Values.Count == 0)
                            throw new BadRequestException($"'{specFilter.Key}' needs at least one option.");

                        // Each slug is looked up only in this question's options, so "atx" can't match another question's "atx".
                        foreach (var slug in specFilter.Values)
                        {
                            var option = categorySpecForm.Options.FirstOrDefault(o => o.Slug == slug);

                            if (option == null)
                                throw new BadRequestException($"'{slug}' is not one of the choices for '{specFilter.Key}'.");

                            specValue.SpecOptionIds.Add(option.Id);
                        }
                        break;

                    case SpecDataType.Number:
                        if (specFilter.Values.Count == 0 && !specFilter.Min.HasValue && !specFilter.Max.HasValue)
                            throw new BadRequestException($"'{specFilter.Key}' needs a number, a min or a max.");

                        // The number checkboxes, e.g. spec.vram_gb=12,16
                        foreach (var text in specFilter.Values)
                        {
                            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                                throw new BadRequestException($"'{text}' is not a number for '{specFilter.Key}'.");

                            specValue.NumberValues.Add(number);
                        }

                        // Only true when both are sent and min is bigger. A missing one makes the comparison false.
                        if (specFilter.Min > specFilter.Max)
                            throw new BadRequestException($"The min of '{specFilter.Key}' is bigger than its max.");

                        specValue.Min = specFilter.Min;
                        specValue.Max = specFilter.Max;
                        break;

                    case SpecDataType.Boolean:
                        // Only one answer makes sense here: true or false.
                        if (specFilter.Values.Count != 1 || !bool.TryParse(specFilter.Values[0], out var boolValue))
                            throw new BadRequestException($"'{specFilter.Key}' needs true or false.");

                        specValue.BoolValue = boolValue;
                        break;

                    default:
                        // Text questions can never be filterable, so this is only a safety net.
                        throw new BadRequestException($"'{specFilter.Key}' can't be used as a filter.");
                }

                specValueDict.Add(categorySpecForm.SpecAttributeId, specValue);
            }

            return specValueDict;
        }

        private async Task<List<Guid>> GetCategoryAndDescendantIdsAsync(string slug)
        {
            var categories=await _categoryQueries.GetAllCategoriesAsync();

            // On the products list an unknown category is a bad filter value, so 400 (the filters endpoint uses 404).
            var categoryIds = CategoryTreeHelper.GetCategoryAndDescendantIds(categories, slug)
                ?? throw new BadRequestException("There is no category with this slug");

            return categoryIds;
        }

        public async Task<bool> RemoveImageAsync(Guid productId, Guid imageId)
        {
            var imageEnt = await _productRepository.GetProductImageByIdAsync(productId, imageId);

            if(imageEnt== null)
            {
                throw new NotFoundException($"product with id {productId} or image id {imageId} not found");
            }

            if (!imageEnt.IsMain)
            {
                _productRepository.DeleteProductImage(imageEnt);

                await _productRepository.SaveChangesAsync();
            }
            else
            {
                var productImgs = await _productRepository.GetProductImagesAsync(productId);

                var numberOfImgs = productImgs.Count();

                if (numberOfImgs == 1)
                {
                    throw new BadRequestException("cant delete the image, there is only one image left");
                }

                //this to get the display order of the next image that after the main image 
                var nextProcductImg = productImgs.Where(pi =>pi.Id!=imageEnt.Id && pi.DisplayOrder > imageEnt.DisplayOrder ).FirstOrDefault();

                //if no image after the main then it will get the first image in the display order
                if (nextProcductImg == null)
                {
                    nextProcductImg = productImgs.First(pi => pi.Id != imageEnt.Id);
                }

                _productRepository.DeleteProductImage(imageEnt);

                nextProcductImg.IsMain = true;

                await _productRepository.SaveChangesAsync();
            }

            return true;

        }

        public async Task<bool> ToggleProductStatusAsync(Guid id)
        {
            var productEnt = await _productRepository.GetProductByIdAsync(id);

            if (productEnt == null)
            {
                throw new NotFoundException($"Product with id {id} not found");
            }

            productEnt.IsActive = !productEnt.IsActive;

            await _productRepository.SaveChangesAsync();

            return productEnt.IsActive;
        }

        public async Task<AdminProductDto> GetAdminProductByIdAsync(Guid productId)
        {
            return await _adminProductQueries.GetAdminProductByIdAsync(productId) ?? throw new NotFoundException($"Product with id {productId} not found");
        }

        public async Task<AdminProductDto> UpdateProductAsync(Guid productId, UpdateProductDto updateProductDto)
        {
            var productEntUpdate =await _productRepository.GetProductByIdAsync(productId);

            if (productEntUpdate == null)
            {
                throw new NotFoundException($"Product with id {productId} not found");
            }

            if(productEntUpdate.CategoryId!= updateProductDto.CategoryId)
            {
                var hasChildren = await _categoryRepository.CategoryHasChildrenAsync(updateProductDto.CategoryId)
               ?? throw new BadRequestException("Wrong category id, there is no category with this id");

                if (hasChildren)
                    throw new BadRequestException("Choose a last-level category, such as Graphic Cards");

                if (await _productRepository.IsProductHasAnswersAsync(productId))
                    throw new ConflictException("This product has spec answers. Clear its specs first, then change its category.");
            }

            if (updateProductDto.ManufacturerPartNumber != null)
            {
                // productId is passed so this product doesn't count as its own duplicate
                var duplicated = await _productRepository.IsMPNAlreadyExistsAsync(updateProductDto.Brand, updateProductDto.ManufacturerPartNumber, productId);

                if (duplicated)
                    throw new ConflictException($"{updateProductDto.Brand} already has a product with MPN {updateProductDto.ManufacturerPartNumber}");
            }

            foreach (var item in productEntUpdate.Variants)
            {
                if(updateProductDto.BasePrice + item.PriceAdjustment <= 0)
                    throw new BadRequestException("final price must be more than 0");
            }

            _mapper.Map(updateProductDto, productEntUpdate);

            productEntUpdate.UpdatedAt = DateTime.UtcNow;

            await _productRepository.SaveChangesAsync();

            return await _adminProductQueries.GetAdminProductByIdAsync(productId) ?? throw new InvalidOperationException("Failed to retrieve product after update");
        }

        public async Task<AdminVariantDto> UpdateVariantAsync(Guid productId, Guid variantId, UpdateVariantDto updateVariantDto)
        {
            var variantEnt =await _productRepository.GetProductVariantByIdAsync(productId, variantId);

            if (variantEnt == null)
            {
                throw new NotFoundException($"Product with id {productId} or variant with id {variantId} not found");
            }

            if (await _productRepository.IsSKUAlreadyExistsAsync(updateVariantDto.SKU, variantId))
            {
                throw new BadRequestException("SKU is not unique");
            }

            var basePrice = await _productRepository.GetProductBasePriceAsync(productId);

            var finalPrice = basePrice + updateVariantDto.PriceAdjustment;

            if(finalPrice <= 0)
            {
                throw new BadRequestException("final price must be more than 0");
            }

            _mapper.Map(updateVariantDto,variantEnt);

            await _productRepository.SaveChangesAsync();

             
            return await _adminProductQueries.GetAdminVariantByIdAsync(productId, variantId) ?? throw new InvalidOperationException("Failed to retrieve product after update");
        }
    }
}
