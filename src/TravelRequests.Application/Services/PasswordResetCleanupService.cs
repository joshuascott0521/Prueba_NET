using Microsoft.Extensions.Logging;
using TravelRequests.Domain.Interfaces;

namespace TravelRequests.Application.Services;

public class PasswordResetCleanupService : IPasswordResetCleanupService
{
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly ILogger<PasswordResetCleanupService> _logger;

    public PasswordResetCleanupService(
        IPasswordResetRepository passwordResetRepository,
        ILogger<PasswordResetCleanupService> logger)
    {
        _passwordResetRepository = passwordResetRepository;
        _logger = logger;
    }

    public async Task CleanupExpiredCodesAsync()
    {
        try
        {
            _logger.LogInformation("Starting cleanup of expired password reset codes");
            await _passwordResetRepository.DeleteExpiredCodesAsync();
            _logger.LogInformation("Cleanup of expired password reset codes completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during cleanup of expired password reset codes");
            throw;
        }
    }
}
