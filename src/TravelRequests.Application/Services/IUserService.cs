using TravelRequests.Application.Common;
using TravelRequests.Application.DTOs.Users;

namespace TravelRequests.Application.Services;

public interface IUserService
{
    Task<Result<IEnumerable<UserDto>>> GetAllUsersAsync();
    Task<Result<UserDto>> GetUserByIdAsync(int id);
}
