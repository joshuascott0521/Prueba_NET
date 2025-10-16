using TravelRequests.Application.Common;
using TravelRequests.Application.DTOs.TravelRequests;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;

namespace TravelRequests.Application.Services;

public class TravelRequestService : ITravelRequestService
{
    private readonly ITravelRequestRepository _travelRequestRepository;
    private readonly IUserRepository _userRepository;

    public TravelRequestService(
        ITravelRequestRepository travelRequestRepository,
        IUserRepository userRepository)
    {
        _travelRequestRepository = travelRequestRepository;
        _userRepository = userRepository;
    }

    public async Task<Result<TravelRequestDto>> CreateAsync(int userId, CreateTravelRequestDto request)
    {
        // Validate user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return Result<TravelRequestDto>.Failure("Usuario no encontrado");
        }

        // Validate dates
        if (request.ReturnDate <= request.DepartureDate)
        {
            return Result<TravelRequestDto>.Failure("La fecha de regreso debe ser posterior a la fecha de ida");
        }

        // Validate cities
        if (request.OriginCity.Equals(request.DestinationCity, StringComparison.OrdinalIgnoreCase))
        {
            return Result<TravelRequestDto>.Failure("La ciudad de origen debe ser diferente a la ciudad de destino");
        }

        // Create travel request
        var travelRequest = new TravelRequest
        {
            UserId = userId,
            OriginCity = request.OriginCity,
            DestinationCity = request.DestinationCity,
            DepartureDate = request.DepartureDate,
            ReturnDate = request.ReturnDate,
            Justification = request.Justification,
            Status = "Pendiente"
        };

        await _travelRequestRepository.CreateAsync(travelRequest);

        // Reload to get user data
        var created = await _travelRequestRepository.GetByIdAsync(travelRequest.Id);

        var dto = MapToDto(created!);
        return Result<TravelRequestDto>.Success(dto);
    }

    public async Task<Result<IEnumerable<TravelRequestDto>>> GetAllAsync(int userId, string userRole)
    {
        IEnumerable<TravelRequest> travelRequests;

        if (userRole == "Aprobador")
        {
            // Aprobadores can see all requests
            travelRequests = await _travelRequestRepository.GetAllAsync();
        }
        else
        {
            // Solicitantes can only see their own requests
            travelRequests = await _travelRequestRepository.GetByUserIdAsync(userId);
        }

        var dtos = travelRequests.Select(MapToDto);
        return Result<IEnumerable<TravelRequestDto>>.Success(dtos);
    }

    public async Task<Result<TravelRequestDto>> GetByIdAsync(int id, int userId, string userRole)
    {
        var travelRequest = await _travelRequestRepository.GetByIdAsync(id);
        
        if (travelRequest == null)
        {
            return Result<TravelRequestDto>.Failure("Solicitud no encontrada");
        }

        // Check permissions
        if (userRole != "Aprobador" && travelRequest.UserId != userId)
        {
            return Result<TravelRequestDto>.Failure("No tiene permisos para ver esta solicitud");
        }

        var dto = MapToDto(travelRequest);
        return Result<TravelRequestDto>.Success(dto);
    }

    public async Task<Result<TravelRequestDto>> UpdateStatusAsync(
        int id, 
        int userId, 
        string userRole, 
        UpdateTravelRequestStatusDto request)
    {
        // Only Aprobadores can update status
        if (userRole != "Aprobador")
        {
            return Result<TravelRequestDto>.Failure("Solo los aprobadores pueden cambiar el estado de las solicitudes");
        }

        var travelRequest = await _travelRequestRepository.GetByIdAsync(id);
        
        if (travelRequest == null)
        {
            return Result<TravelRequestDto>.Failure("Solicitud no encontrada");
        }

        // Validate status
        if (request.Status != "Pendiente" && request.Status != "Aprobada" && request.Status != "Rechazada")
        {
            return Result<TravelRequestDto>.Failure("Estado inválido. Debe ser: Pendiente, Aprobada o Rechazada");
        }

        travelRequest.Status = request.Status;
        await _travelRequestRepository.UpdateAsync(travelRequest);

        var dto = MapToDto(travelRequest);
        return Result<TravelRequestDto>.Success(dto);
    }

    private TravelRequestDto MapToDto(TravelRequest travelRequest)
    {
        return new TravelRequestDto
        {
            Id = travelRequest.Id,
            UserId = travelRequest.UserId,
            UserName = travelRequest.User?.Name ?? string.Empty,
            OriginCity = travelRequest.OriginCity,
            DestinationCity = travelRequest.DestinationCity,
            DepartureDate = travelRequest.DepartureDate,
            ReturnDate = travelRequest.ReturnDate,
            Justification = travelRequest.Justification,
            Status = travelRequest.Status,
            CreatedAt = travelRequest.CreatedAt
        };
    }
}
