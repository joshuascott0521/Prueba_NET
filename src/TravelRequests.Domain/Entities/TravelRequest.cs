namespace TravelRequests.Domain.Entities;

public class TravelRequest
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public string CiudadOrigen { get; set; } = string.Empty;
    public string CiudadDestino { get; set; } = string.Empty;
    public DateTime FechaIda { get; set; }
    public DateTime FechaRegreso { get; set; }
    public string Estado { get; set; } = "Pendiente"; // "Pendiente", "Aprobada", "Rechazada"
    
    // Navigation property
    public User User { get; set; } = null!;
}
