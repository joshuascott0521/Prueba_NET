using TravelRequests.Domain.Entities;

namespace TravelRequests.Domain.Interfaces;

public interface ITravelRequestRepository
{
    Task<TravelRequest?> GetByIdAsync(int id);
    Task<IEnumerable<TravelRequest>> GetAllAsync();
    Task<IEnumerable<TravelRequest>> GetByUserIdAsync(int userId);
    Task<TravelRequest> CreateAsync(TravelRequest travelRequest);
    Task UpdateAsync(TravelRequest travelRequest);
    Task DeleteAsync(int id);
}
