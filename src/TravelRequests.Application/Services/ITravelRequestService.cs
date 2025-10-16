using TravelRequests.Application.Common;
using TravelRequests.Application.DTOs.TravelRequests;

namespace TravelRequests.Application.Services;

public interface ITravelRequestService
{
    Task<Result<TravelRequestDto>> CreateAsync(int userId, CreateTravelRequestDto request);
    Task<Result<IEnumerable<TravelRequestDto>>> GetAllAsync(int userId, string userRole);
    Task<Result<TravelRequestDto>> GetByIdAsync(int id, int userId, string userRole);
    Task<Result<TravelRequestDto>> UpdateStatusAsync(int id, int userId, string userRole, UpdateTravelRequestStatusDto request);
}
