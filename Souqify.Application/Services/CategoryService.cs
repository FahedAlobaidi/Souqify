

using AutoMapper;
using Souqify.Application.DTOs.Category;
using Souqify.Application.Exceptions;
using Souqify.Application.Helpers;
using Souqify.Application.Interfaces;
using Souqify.Domain.Entities;
using Souqify.Domain.Entities.Enums;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Souqify.Application.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICategoryQueries _categoryQueries;
        private readonly IProductQueries _productQueries;
        private readonly ISpecQueries _specQueries;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository,ICategoryQueries categoryQueries, IProductQueries productQueries, ISpecQueries specQueries, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _categoryQueries = categoryQueries;
            _productQueries = productQueries;
            _specQueries = specQueries;
            _mapper = mapper;
        }

        public async Task<CategoryDto> AddCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            if (createCategoryDto == null)
            {
                throw new BadRequestException("Category fields must not be empty");
            }

            //only if there a parent call this repo method
            if(createCategoryDto.ParentId is Guid parentId)
            {
                var parentCategory=await _categoryRepository.IsCategoryExistOrHasProductsAsync(parentId)
                    ?? throw new BadRequestException("Parent category not found");

                if(parentCategory)
                    throw new BadRequestException("The parent already holds products.");

                // Only a last-level category can have a spec form, so a parent with a form can't get a child.
                if (await _categoryRepository.CategoryHasSpecsAsync(parentId))
                    throw new BadRequestException("The parent category has a spec form. Remove its form first, or add the child somewhere else.");
            }

            if(await _categoryRepository.IsCategoryNameUnique(createCategoryDto.Name,createCategoryDto.ParentId))
            {
                throw new BadRequestException("Category with this name is already exist");
            }
            
            if(createCategoryDto.Slug == null)
            {
                var name = Regex.Replace(createCategoryDto.Name.ToLowerInvariant(), "[^a-z0-9]+","-");

                createCategoryDto.Slug = name.Trim('-');
            }

            createCategoryDto.Description ??= string.Empty;

            if (await _categoryRepository.IsCategorySlugExist(createCategoryDto.Slug))
            {
                throw new BadRequestException("Category with this slug is already exist");
            }

            var categoryEnt = _mapper.Map<Category>(createCategoryDto);

            categoryEnt.Id = Guid.NewGuid();

            _categoryRepository.AddCategoryAsync(categoryEnt);

            await _categoryRepository.SaveChangesAsync();

            _categoryQueries.RemoveCategoriesCache();

            return await _categoryQueries.GetCategoryByIdAsync(categoryEnt.Id)?? throw new BadRequestException("Failed to retrieve category after creation");
        }

        // CAT-6: everything the filter sidebar needs for one category, for GET /api/categories/{slug}/filters.
        // A last-level category gets its filterable questions with counts, plus brands and the price range.
        // A parent category gets only brands and the price range, counted over all the categories under it.
        public async Task<CategoryFiltersDto> GetCategoryFiltersAsync(string slug)
        {
            var categories = await _categoryQueries.GetAllCategoriesAsync();

            // The slug is part of the path, so an unknown one is a 404 (on the products list it's a 400 instead).
            var categoryIds = CategoryTreeHelper.GetCategoryAndDescendantIds(categories, slug)
                ?? throw new NotFoundException($"There is no category with the slug '{slug}'.");

            CategoryFiltersDto categoryFiltersDto = new CategoryFiltersDto();

            categoryFiltersDto.Brands = await _productQueries.GetBrandCountsAsync(categoryIds);

            var priceRange = await _productQueries.GetPriceRangeAsync(categoryIds);
            categoryFiltersDto.MinPrice = priceRange.Min;
            categoryFiltersDto.MaxPrice = priceRange.Max;

            // A parent category gives more than one id (itself and its children). Spec questions only live on a last-level form.
            if (categoryIds.Count > 1)
                return categoryFiltersDto;

            var categoryId = categoryIds[0];

            var categoryForm = await _specQueries.GetCategoryFormAsync(categoryId);

            var specOptionCount = await _specQueries.GetSpecOptionCountsAsync(categoryId);
            var countByOptionId = specOptionCount.ToDictionary(o => o.OptionId, o => o.Count);

            var specNumberCount = await _specQueries.GetSpecNumberCountsAsync(categoryId);

            // A lookup, not a dictionary: one question has many numbers (12 GB and 16 GB share the same SpecAttributeId),
            // and a dictionary allows only one value per key. numbersBySpecAttributeId[id] gives all of that question's numbers,
            // smallest first (the query sorts them), or an empty list if no active product answered it.
            var numbersBySpecAttributeId = specNumberCount.ToLookup(c => c.SpecAttributeId);

            var specBoolCount = await _specQueries.GetSpecBoolCountsAsync(categoryId);

            foreach (var form in categoryForm)
            {
                // CAT-5 answers 400 for a key that isn't filterable, so the sidebar must never offer one.
                if (!form.IsFilterable)
                    continue;

                SpecFilterGroupDto specFilterGroupDto = new SpecFilterGroupDto();

                specFilterGroupDto.Key = form.Key;
                specFilterGroupDto.Name = form.Name;
                specFilterGroupDto.Unit = form.Unit;
                specFilterGroupDto.DataType = form.DataType;

                if (form.DataType == SpecDataType.MultiOption || form.DataType == SpecDataType.Option)
                {
                    foreach (var option in form.Options)
                    {
                        var choice = new SpecFilterChoiceDto();

                        if (!countByOptionId.TryGetValue(option.Id, out var count))
                            continue;

                        choice.Value = option.Value;
                        choice.Slug = option.Slug;
                        choice.Count = count;

                        specFilterGroupDto.Choices.Add(choice);
                    }
                }
                else if (form.DataType == SpecDataType.Number)
                {
                    // One loop over this question's numbers does three jobs: Min, Max and one choice per number.
                    // No answers means an empty list, so the loop runs 0 times and the empty group is left out below.
                    foreach (var numberCount in numbersBySpecAttributeId[form.SpecAttributeId])
                    {
                        if (specFilterGroupDto.Min == null || numberCount.Number < specFilterGroupDto.Min)
                            specFilterGroupDto.Min = numberCount.Number;

                        if (specFilterGroupDto.Max == null || numberCount.Number > specFilterGroupDto.Max)
                            specFilterGroupDto.Max = numberCount.Number;

                        var choice = new SpecFilterChoiceDto();
                        var numberText = FormatSpecNumber(numberCount.Number);

                        choice.Slug = numberText;
                        if (form.Unit != null)
                        {
                            choice.Value = $"{numberText} {form.Unit}";
                        }
                        else
                        {
                            choice.Value = numberText;
                        }

                        choice.Count = numberCount.Count;

                        specFilterGroupDto.Choices.Add(choice);
                    }
                }
                else if (form.DataType == SpecDataType.Boolean)
                {
                    int yesCount = 0;
                    int noCount = 0;

                    foreach (var boolCount in specBoolCount)
                    {
                        if (boolCount.SpecAttributeId != form.SpecAttributeId)
                            continue;

                        if (boolCount.Value)
                            yesCount = boolCount.Count;
                        else
                            noCount = boolCount.Count;
                    }

                    // "true" and "false" are exactly what CAT-5 accepts after spec.{Key}=. A side with 0 products is left out.
                    if (yesCount > 0)
                    {
                        var yesChoice = new SpecFilterChoiceDto();
                        yesChoice.Slug = "true";
                        yesChoice.Value = "Yes";
                        yesChoice.Count = yesCount;

                        specFilterGroupDto.Choices.Add(yesChoice);
                    }

                    if (noCount > 0)
                    {
                        var noChoice = new SpecFilterChoiceDto();
                        noChoice.Slug = "false";
                        noChoice.Value = "No";
                        noChoice.Count = noCount;

                        specFilterGroupDto.Choices.Add(noChoice);
                    }
                }

                // A question no active product answered (or a Text question) has no choices, and the ticket leaves empty groups out.
                if (specFilterGroupDto.Choices.Count > 0)
                    categoryFiltersDto.Specs.Add(specFilterGroupDto);
            }

            return categoryFiltersDto;
        }

        // Turns a stored number into the text CAT-5 reads back: 12.000 -> "12", 5.400 -> "5.4".
        // NumberValue keeps 3 decimals in the database, so "0.###" shows at most 3 and drops the zeros.
        // InvariantCulture always writes "." as the decimal point, whatever language the server runs in.
        private static string FormatSpecNumber(decimal number)
        {
            return number.ToString("0.###", CultureInfo.InvariantCulture);
        }
    }
}
