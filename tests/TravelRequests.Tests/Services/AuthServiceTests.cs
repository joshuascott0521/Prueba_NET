using FluentAssertions;
using Moq;
using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Interfaces;
using TravelRequests.Application.Services;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;
using Xunit;

namespace TravelRequests.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordResetRepository> _passwordResetRepositoryMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordResetRepositoryMock = new Mock<IPasswordResetRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();

        _authService = new AuthService(
            _userRepositoryMock.Object,
            _passwordResetRepositoryMock.Object,
            _passwordHasherMock.Object,
            _jwtTokenGeneratorMock.Object
        );
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "Password123!",
            Role = "Solicitante"
        };

        _userRepositoryMock.Setup(x => x.EmailExistsAsync(request.Email))
            .ReturnsAsync(false);

        _passwordHasherMock.Setup(x => x.HashPassword(request.Password))
            .Returns("hashed_password");

        _jwtTokenGeneratorMock.Setup(x => x.GenerateToken(It.IsAny<int>(), request.Email, request.Role))
            .Returns("jwt_token");

        _userRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 1; return u; });

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be(request.Email);
        result.Data.Name.Should().Be(request.Name);
        result.Data.Role.Should().Be(request.Role);
        result.Data.Token.Should().Be("jwt_token");
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldReturnFailure()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "existing@example.com",
            Password = "Password123!",
            Role = "Solicitante"
        };

        _userRepositoryMock.Setup(x => x.EmailExistsAsync(request.Email))
            .ReturnsAsync(true);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El correo electrónico ya está registrado");
    }

    [Fact]
    public async Task RegisterAsync_WithInvalidRole_ShouldReturnFailure()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "Password123!",
            Role = "InvalidRole"
        };

        _userRepositoryMock.Setup(x => x.EmailExistsAsync(request.Email))
            .ReturnsAsync(false);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El rol debe ser 'Solicitante' o 'Aprobador'");
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnSuccess()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var user = new User
        {
            Id = 1,
            Name = "Test User",
            Email = request.Email,
            PasswordHash = "hashed_password",
            Role = "Solicitante"
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.VerifyPassword(request.Password, user.PasswordHash))
            .Returns(true);

        _jwtTokenGeneratorMock.Setup(x => x.GenerateToken(user.Id, user.Email, user.Role))
            .Returns("jwt_token");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be(user.Email);
        result.Data.Token.Should().Be("jwt_token");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ShouldReturnFailure()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "nonexistent@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Credenciales inválidas");
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldReturnFailure()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        var user = new User
        {
            Id = 1,
            Email = request.Email,
            PasswordHash = "hashed_password",
            Role = "Solicitante"
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.VerifyPassword(request.Password, user.PasswordHash))
            .Returns(false);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Credenciales inválidas");
    }

    [Fact]
    public async Task RequestPasswordResetAsync_WithValidEmail_ShouldReturnCode()
    {
        // Arrange
        var request = new RequestPasswordResetDto
        {
            Email = "test@example.com"
        };

        var user = new User
        {
            Id = 1,
            Email = request.Email
        };

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordResetRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<PasswordResetCode>()))
            .ReturnsAsync((PasswordResetCode prc) => prc);

        // Act
        var result = await _authService.RequestPasswordResetAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Code.Should().NotBeNullOrEmpty();
        result.Data.Code.Length.Should().Be(6);
        result.Data.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(5), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ResetPasswordAsync_WithValidCode_ShouldUpdatePassword()
    {
        // Arrange
        var request = new ResetPasswordDto
        {
            Email = "test@example.com",
            Code = "ABC123",
            NewPassword = "NewPassword123!"
        };

        var user = new User
        {
            Id = 1,
            Email = request.Email,
            PasswordHash = "old_hash"
        };

        var resetCode = new PasswordResetCode
        {
            Id = 1,
            UserId = user.Id,
            Code = request.Code,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false,
            User = user
        };

        _passwordResetRepositoryMock.Setup(x => x.GetValidCodeAsync(request.Email, request.Code))
            .ReturnsAsync(resetCode);

        _userRepositoryMock.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasherMock.Setup(x => x.HashPassword(request.NewPassword))
            .Returns("new_hash");

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be("Contraseña actualizada exitosamente");
        _userRepositoryMock.Verify(x => x.UpdateAsync(It.Is<User>(u => u.PasswordHash == "new_hash")), Times.Once);
        _passwordResetRepositoryMock.Verify(x => x.MarkAsUsedAsync(resetCode.Id), Times.Once);
    }
}
