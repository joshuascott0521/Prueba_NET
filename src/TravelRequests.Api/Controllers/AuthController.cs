using Microsoft.AspNetCore.Mvc;
using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Services;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        _logger.LogInformation("Attempting to register user with email: {Email}", request.Email);
        
        var result = await _authService.RegisterAsync(request);
        
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Registration failed for email: {Email}. Error: {Error}", request.Email, result.ErrorMessage);
            return BadRequest(new { message = result.ErrorMessage, errors = result.Errors });
        }

        _logger.LogInformation("User registered successfully: {Email}", request.Email);
        return Ok(result.Data);
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        _logger.LogInformation("Login attempt for email: {Email}", request.Email);
        
        var result = await _authService.LoginAsync(request);
        
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Login failed for email: {Email}", request.Email);
            return Unauthorized(new { message = result.ErrorMessage });
        }

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);
        return Ok(result.Data);
    }

    /// <summary>
    /// Solicitar código de recuperación de contraseña
    /// </summary>
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] RequestPasswordResetDto request)
    {
        _logger.LogInformation("Password reset requested for email: {Email}", request.Email);
        
        var result = await _authService.RequestPasswordResetAsync(request);
        
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Password reset request failed for email: {Email}", request.Email);
            return BadRequest(new { message = result.ErrorMessage });
        }

        _logger.LogInformation("Password reset code generated for email: {Email}", request.Email);
        return Ok(result.Data);
    }

    /// <summary>
    /// Cambiar contraseña con código de verificación
    /// </summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
    {
        _logger.LogInformation("Password reset attempt for email: {Email}", request.Email);
        
        var result = await _authService.ResetPasswordAsync(request);
        
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Password reset failed for email: {Email}", request.Email);
            return BadRequest(new { message = result.ErrorMessage });
        }

        _logger.LogInformation("Password reset successfully for email: {Email}", request.Email);
        return Ok(new { message = result.Data });
    }
}
