

using FluentValidation;
using Souqify.Application.DTOs.Product;

namespace Souqify.Application.Validations.Product
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(p => p.Name).NotEmpty().MaximumLength(200);
            RuleFor(p => p.Description).NotEmpty().MaximumLength(2000);
            RuleFor(p => p.BasePrice).GreaterThan(0);
            RuleFor(p => p.CategoryId).NotEmpty();
            RuleFor(p => p.Brand).NotEmpty().MaximumLength(100);
            // CAT-7: optional, but when it's sent it must be a real value ("" would break the (Brand, MPN) unique index)
            RuleFor(p => p.ManufacturerPartNumber)
                .NotEmpty().WithMessage("ManufacturerPartNumber can be left out, but it can't be sent empty")
                .MaximumLength(50)
                .When(p => p.ManufacturerPartNumber != null);
            RuleFor(p => p.Variants).NotEmpty().WithMessage("At least one variant is required");
            RuleForEach(p => p.Variants).SetValidator(new CreateVariantValidator());
            RuleFor(p => p.ProductImages).NotEmpty().WithMessage("At least one image is required");
            RuleForEach(p => p.ProductImages).SetValidator(new CreateImageValidator());

        }
    }
}
