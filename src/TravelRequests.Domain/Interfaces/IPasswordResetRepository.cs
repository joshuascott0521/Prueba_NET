using TravelRequests.Domain.Entities;

namespace TravelRequests.Domain.Interfaces;

public interface IPasswordResetRepository
{
    Task<PasswordResetCode> CreateAsync(PasswordResetCode resetCode);
    Task<PasswordResetCode?> GetValidCodeAsync(string email, string code);
    Task MarkAsUsedAsync(int id);
    Task DeleteExpiredCodesAsync();
}
