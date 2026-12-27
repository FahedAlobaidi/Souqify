

using FluentValidation;
using Souqify.Application.DTOs.Auth;

namespace Souqify.Application.Validations.Auth
{
    public class ResetPasswordRequestValidator:AbstractValidator<ResetPasswordRequestDto>
    {
        public ResetPasswordRequestValidator()
        {
            RuleFor(rp => rp.Email).NotEmpty().EmailAddress().MaximumLength(200);
            RuleFor(rp => rp.Token).NotEmpty();
            RuleFor(rp => rp.NewPassword).NotEmpty();
            RuleFor(rp => rp.ConfirmPassword).Equal(rp => rp.NewPassword).WithMessage("Passwords do not match.");
        }
    }
}
