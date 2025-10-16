using TravelRequests.Application.Services;

namespace TravelRequests.Api.BackgroundServices;

public class PasswordResetCleanupHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PasswordResetCleanupHostedService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(10);

    public PasswordResetCleanupHostedService(
        IServiceProvider serviceProvider,
        ILogger<PasswordResetCleanupHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Password Reset Cleanup Service is starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var cleanupService = scope.ServiceProvider.GetRequiredService<IPasswordResetCleanupService>();
                
                await cleanupService.CleanupExpiredCodesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during password reset cleanup");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        _logger.LogInformation("Password Reset Cleanup Service is stopping");
    }
}
