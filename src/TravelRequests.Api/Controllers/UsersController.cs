using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelRequests.Application.Services;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Obtener todos los usuarios (solo para Aprobadores)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Aprobador")]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all users");
        
        var result = await _userService.GetAllUsersAsync();
        
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Fetching user with ID: {UserId}", id);
        
        var result = await _userService.GetUserByIdAsync(id);
        
        if (!result.IsSuccess)
        {
            return NotFound(new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }
}
