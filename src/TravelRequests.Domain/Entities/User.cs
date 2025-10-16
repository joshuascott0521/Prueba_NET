namespace TravelRequests.Domain.Entities;

public class User
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty; // "Solicitante" or "Aprobador"
    
    // Navigation property
    public ICollection<TravelRequest> TravelRequests { get; set; } = new List<TravelRequest>();
}
