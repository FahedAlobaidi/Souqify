
using Souqify.Application.DTOs.Auth;
using Souqify.Domain.Entities;

namespace Souqify.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerRequestDto);
        Task ForgotPasswordAsync(string email);
        Task<AuthResponseDto> RefreshAsync(string refreshTokenString);
        Task ResetPassword(ResetPasswordRequestDto resetPasswordRequestDto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
    }
}
