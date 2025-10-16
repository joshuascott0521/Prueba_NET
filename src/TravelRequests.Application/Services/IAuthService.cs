using TravelRequests.Application.Common;
using TravelRequests.Application.DTOs.Auth;

namespace TravelRequests.Application.Services;

public interface IAuthService
{
    Task<Result<LoginResponseDto>> RegisterAsync(RegisterRequestDto request);
    Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    Task<Result<PasswordResetCodeResponseDto>> RequestPasswordResetAsync(RequestPasswordResetDto request);
    Task<Result<string>> ResetPasswordAsync(ResetPasswordDto request);
}
