namespace TravelRequests.Application.Services;

public interface IPasswordResetCleanupService
{
    Task CleanupExpiredCodesAsync();
}
