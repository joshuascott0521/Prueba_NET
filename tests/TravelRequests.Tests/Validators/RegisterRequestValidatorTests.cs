using FluentAssertions;
using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Validators;
using Xunit;

namespace TravelRequests.Tests.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator;

    public RegisterRequestValidatorTests()
    {
        _validator = new RegisterRequestValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldPass()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "Password123!",
            Role = "Solicitante"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WithEmptyName_ShouldFail(string name)
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = name,
            Email = "test@example.com",
            Password = "Password123!",
            Role = "Solicitante"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("test@")]
    public void Validate_WithInvalidEmail_ShouldFail(string email)
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = email,
            Password = "Password123!",
            Role = "Solicitante"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("short")]
    [InlineData("nouppercaseornumber")]
    [InlineData("NOLOWERCASE123")]
    [InlineData("NoNumbers")]
    public void Validate_WithWeakPassword_ShouldFail(string password)
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = password,
            Role = "Solicitante"
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Theory]
    [InlineData("InvalidRole")]
    [InlineData("Admin")]
    [InlineData("")]
    public void Validate_WithInvalidRole_ShouldFail(string role)
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "Password123!",
            Role = role
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Role");
    }
}
