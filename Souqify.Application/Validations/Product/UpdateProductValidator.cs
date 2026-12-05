using FluentValidation;
using Souqify.Application.DTOs.Product;

namespace Souqify.Application.Validations.Product
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(p => p.Name).NotEmpty().MaximumLength(200);
            RuleFor(p => p.Description).NotEmpty().MaximumLength(2000);
            RuleFor(p => p.BasePrice).GreaterThan(0);
            // CAT-7: the "was" price. Optional; when it's set it must be above BasePrice, or there is no sale.
            RuleFor(p => p.CompareAtPrice)
                .GreaterThan(p => p.BasePrice).WithMessage("CompareAtPrice is the old price, so it must be bigger than BasePrice")
                .When(p => p.CompareAtPrice != null);
            RuleFor(p => p.CategoryId).NotEmpty();
            RuleFor(p => p.Brand).NotEmpty().MaximumLength(100);
            // CAT-7: optional, but when it's sent it must be a real value ("" would break the (Brand, MPN) unique index)
            RuleFor(p => p.ManufacturerPartNumber)
                .NotEmpty().WithMessage("ManufacturerPartNumber can be left out, but it can't be sent empty")
                .MaximumLength(50)
                .When(p => p.ManufacturerPartNumber != null);
        }
    }
}
