using FluentValidation;
using Souqify.Application.DTOs.Auth;

namespace Souqify.Application.Validations.Auth
{
    public class ForgotPasswordRequestValidator:AbstractValidator<ForgotPasswordRequestDto>
    {
        public ForgotPasswordRequestValidator()
        {
            RuleFor(fp => fp.Email).NotEmpty().EmailAddress().MaximumLength(200);
        }
    }
}
