using TravelRequests.Application.Common;
using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Interfaces;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;
using TravelRequests.Infrastructure.Security;

namespace TravelRequests.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IPasswordResetRepository passwordResetRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordResetRepository = passwordResetRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<LoginResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        // Check if email already exists
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            return Result<LoginResponseDto>.Failure("El correo electrónico ya está registrado");
        }

        // Validate role
        if (request.Role != "Solicitante" && request.Role != "Aprobador")
        {
            return Result<LoginResponseDto>.Failure("El rol debe ser 'Solicitante' o 'Aprobador'");
        }

        // Hash password
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        // Create user
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = passwordHash,
            Role = request.Role
        };

        await _userRepository.CreateAsync(user);

        // Generate JWT token
        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email, user.Role);

        var response = new LoginResponseDto
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role
        };

        return Result<LoginResponseDto>.Success(response);
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return Result<LoginResponseDto>.Failure("Credenciales inválidas");
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<LoginResponseDto>.Failure("Credenciales inválidas");
        }

        // Generate JWT token
        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email, user.Role);

        var response = new LoginResponseDto
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role
        };

        return Result<LoginResponseDto>.Success(response);
    }

    public async Task<Result<PasswordResetCodeResponseDto>> RequestPasswordResetAsync(RequestPasswordResetDto request)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return Result<PasswordResetCodeResponseDto>.Failure("Usuario no encontrado");
        }

        var code = SecurityHelper.GenerateSecureCode(6);
        var expiresAt = DateTime.UtcNow.AddMinutes(5);

        // Save reset code
        var resetCode = new PasswordResetCode
        {
            UserId = user.Id,
            Code = code,
            ExpiresAt = expiresAt,
            IsUsed = false
        };

        await _passwordResetRepository.CreateAsync(resetCode);

        var response = new PasswordResetCodeResponseDto
        {
            Code = code,
            Message = "Código de recuperación generado. Expira en 5 minutos.",
            ExpiresAt = expiresAt
        };

        return Result<PasswordResetCodeResponseDto>.Success(response);
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto request)
    {
        // Validate code
        var resetCode = await _passwordResetRepository.GetValidCodeAsync(request.Email, request.Code);
        if (resetCode == null)
        {
            return Result<string>.Failure("Código inválido o expirado");
        }

        // Get user
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return Result<string>.Failure("Usuario no encontrado");
        }

        // Hash new password
        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        await _userRepository.UpdateAsync(user);

        // Mark code as used
        await _passwordResetRepository.MarkAsUsedAsync(resetCode.Id);

        return Result<string>.Success("Contraseña actualizada exitosamente");
    }
}
