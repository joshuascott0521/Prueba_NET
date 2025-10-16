using FluentAssertions;
using Moq;
using TravelRequests.Application.DTOs.TravelRequests;
using TravelRequests.Application.Services;
using TravelRequests.Domain.Entities;
using TravelRequests.Domain.Interfaces;
using Xunit;

namespace TravelRequests.Tests.Services;

public class TravelRequestServiceTests
{
    private readonly Mock<ITravelRequestRepository> _travelRequestRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly TravelRequestService _travelRequestService;

    public TravelRequestServiceTests()
    {
        _travelRequestRepositoryMock = new Mock<ITravelRequestRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _travelRequestService = new TravelRequestService(
            _travelRequestRepositoryMock.Object,
            _userRepositoryMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var userId = 1;
        var request = new CreateTravelRequestDto
        {
            OriginCity = "Madrid",
            DestinationCity = "Barcelona",
            DepartureDate = DateTime.Today.AddDays(10),
            ReturnDate = DateTime.Today.AddDays(15),
            Justification = "Business meeting"
        };

        var user = new User { Id = userId, Name = "Test User", Email = "test@example.com", Role = "Solicitante" };

        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _travelRequestRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<TravelRequest>()))
            .ReturnsAsync((TravelRequest tr) => { tr.Id = 1; return tr; });

        _travelRequestRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) => new TravelRequest
            {
                Id = id,
                UserId = userId,
                User = user,
                OriginCity = request.OriginCity,
                DestinationCity = request.DestinationCity,
                DepartureDate = request.DepartureDate,
                ReturnDate = request.ReturnDate,
                Justification = request.Justification,
                Status = "Pendiente",
                CreatedAt = DateTime.UtcNow
            });

        // Act
        var result = await _travelRequestService.CreateAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.OriginCity.Should().Be(request.OriginCity);
        result.Data.DestinationCity.Should().Be(request.DestinationCity);
        result.Data.Status.Should().Be("Pendiente");
    }

    [Fact]
    public async Task CreateAsync_WithSameCities_ShouldReturnFailure()
    {
        // Arrange
        var userId = 1;
        var request = new CreateTravelRequestDto
        {
            OriginCity = "Madrid",
            DestinationCity = "Madrid",
            DepartureDate = DateTime.Today.AddDays(10),
            ReturnDate = DateTime.Today.AddDays(15),
            Justification = "Business meeting"
        };

        var user = new User { Id = userId };
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _travelRequestService.CreateAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("La ciudad de origen debe ser diferente a la ciudad de destino");
    }

    [Fact]
    public async Task CreateAsync_WithInvalidDates_ShouldReturnFailure()
    {
        // Arrange
        var userId = 1;
        var request = new CreateTravelRequestDto
        {
            OriginCity = "Madrid",
            DestinationCity = "Barcelona",
            DepartureDate = DateTime.Today.AddDays(15),
            ReturnDate = DateTime.Today.AddDays(10),
            Justification = "Business meeting"
        };

        var user = new User { Id = userId };
        _userRepositoryMock.Setup(x => x.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _travelRequestService.CreateAsync(userId, request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("La fecha de regreso debe ser posterior a la fecha de ida");
    }

    [Fact]
    public async Task GetAllAsync_AsSolicitante_ShouldReturnOnlyOwnRequests()
    {
        // Arrange
        var userId = 1;
        var userRole = "Solicitante";

        var requests = new List<TravelRequest>
        {
            new TravelRequest { Id = 1, UserId = userId, User = new User { Name = "User 1" } },
            new TravelRequest { Id = 2, UserId = userId, User = new User { Name = "User 1" } }
        };

        _travelRequestRepositoryMock.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(requests);

        // Act
        var result = await _travelRequestService.GetAllAsync(userId, userRole);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.Should().OnlyContain(tr => tr.UserId == userId);
    }

    [Fact]
    public async Task GetAllAsync_AsAprobador_ShouldReturnAllRequests()
    {
        // Arrange
        var userId = 1;
        var userRole = "Aprobador";

        var requests = new List<TravelRequest>
        {
            new TravelRequest { Id = 1, UserId = 1, User = new User { Name = "User 1" } },
            new TravelRequest { Id = 2, UserId = 2, User = new User { Name = "User 2" } },
            new TravelRequest { Id = 3, UserId = 3, User = new User { Name = "User 3" } }
        };

        _travelRequestRepositoryMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(requests);

        // Act
        var result = await _travelRequestService.GetAllAsync(userId, userRole);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().HaveCount(3);
    }

    [Fact]
    public async Task UpdateStatusAsync_AsAprobador_ShouldUpdateStatus()
    {
        // Arrange
        var requestId = 1;
        var userId = 2;
        var userRole = "Aprobador";
        var statusUpdate = new UpdateTravelRequestStatusDto { Status = "Aprobada" };

        var travelRequest = new TravelRequest
        {
            Id = requestId,
            UserId = 1,
            User = new User { Name = "User 1" },
            Status = "Pendiente"
        };

        _travelRequestRepositoryMock.Setup(x => x.GetByIdAsync(requestId))
            .ReturnsAsync(travelRequest);

        // Act
        var result = await _travelRequestService.UpdateStatusAsync(requestId, userId, userRole, statusUpdate);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Status.Should().Be("Aprobada");
        _travelRequestRepositoryMock.Verify(x => x.UpdateAsync(It.Is<TravelRequest>(tr => tr.Status == "Aprobada")), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_AsSolicitante_ShouldReturnFailure()
    {
        // Arrange
        var requestId = 1;
        var userId = 1;
        var userRole = "Solicitante";
        var statusUpdate = new UpdateTravelRequestStatusDto { Status = "Aprobada" };

        // Act
        var result = await _travelRequestService.UpdateStatusAsync(requestId, userId, userRole, statusUpdate);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Solo los aprobadores pueden cambiar el estado de las solicitudes");
    }
}
