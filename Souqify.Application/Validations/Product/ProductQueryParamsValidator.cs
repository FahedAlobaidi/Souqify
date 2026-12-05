using FluentValidation;
using Souqify.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souqify.Application.Validations.Product
{
    public class ProductQueryParamsValidator : AbstractValidator<ProductQueryParams>
    {
        public ProductQueryParamsValidator()
        {
            // CAT-7.3 step 6: a search longer than 100 characters is a 400, before any query runs.
            // No search (null) is fine, MaximumLength skips null.
            RuleFor(p => p.Search).MaximumLength(100);
        }
    }
}
