namespace CampBooking.Application.Features.Authentication.DTOs;

public class AuthResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? Token { get; set; }

    public DateTime? Expiration { get; set; }
}
