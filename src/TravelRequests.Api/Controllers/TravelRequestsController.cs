using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelRequests.Application.DTOs.TravelRequests;
using TravelRequests.Application.Services;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TravelRequestsController : ControllerBase
{
    private readonly ITravelRequestService _travelRequestService;
    private readonly ILogger<TravelRequestsController> _logger;

    public TravelRequestsController(
        ITravelRequestService travelRequestService,
        ILogger<TravelRequestsController> logger)
    {
        _travelRequestService = travelRequestService;
        _logger = logger;
    }

    /// <summary>
    /// Crear una nueva solicitud de viaje
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTravelRequestDto request)
    {
        var userId = GetUserId();
        _logger.LogInformation("User {UserId} creating travel request", userId);

        var result = await _travelRequestService.CreateAsync(userId, request);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to create travel request for user {UserId}: {Error}", userId, result.ErrorMessage);
            return BadRequest(new { message = result.ErrorMessage, errors = result.Errors });
        }

        _logger.LogInformation("Travel request created successfully: {RequestId}", result.Data!.Id);
        return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result.Data);
    }

    /// <summary>
    /// Obtener todas las solicitudes (Aprobador ve todas, Solicitante solo las propias)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var userRole = GetUserRole();
        
        _logger.LogInformation("User {UserId} with role {Role} fetching travel requests", userId, userRole);

        var result = await _travelRequestService.GetAllAsync(userId, userRole);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtener una solicitud por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();
        var userRole = GetUserRole();
        
        _logger.LogInformation("User {UserId} fetching travel request {RequestId}", userId, id);

        var result = await _travelRequestService.GetByIdAsync(id, userId, userRole);

        if (!result.IsSuccess)
        {
            return NotFound(new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Actualizar el estado de una solicitud (solo Aprobadores)
    /// </summary>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Aprobador")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTravelRequestStatusDto request)
    {
        var userId = GetUserId();
        var userRole = GetUserRole();
        
        _logger.LogInformation("User {UserId} updating status of travel request {RequestId} to {Status}", 
            userId, id, request.Status);

        var result = await _travelRequestService.UpdateStatusAsync(id, userId, userRole, request);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to update travel request {RequestId}: {Error}", id, result.ErrorMessage);
            return BadRequest(new { message = result.ErrorMessage });
        }

        _logger.LogInformation("Travel request {RequestId} status updated to {Status}", id, request.Status);
        return Ok(result.Data);
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    private string GetUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
    }
}
