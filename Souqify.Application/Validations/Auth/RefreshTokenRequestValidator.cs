using FluentValidation;
using Souqify.Application.DTOs.Auth;

namespace Souqify.Application.Validations.Auth
{
    public class RefreshTokenRequestValidator:AbstractValidator<RefreshTokenRequestDto>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(rt => rt.RefreshToken).NotEmpty();
        }
    }
}
