namespace TravelRequests.Application.DTOs.Auth;

public class PasswordResetCodeResponseDto
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
