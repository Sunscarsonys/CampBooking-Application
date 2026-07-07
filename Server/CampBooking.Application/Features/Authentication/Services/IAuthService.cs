using CampBooking.Application.Features.Authentication.DTOs;

namespace CampBooking.Application.Features.Authentication.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);
}
