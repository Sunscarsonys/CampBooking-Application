using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CampBooking.Application.Common;
using CampBooking.Application.Features.Authentication.DTOs;
using CampBooking.Application.Features.Authentication.Services;
using CampBooking.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CampBooking.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _jwtSettings = jwtSettings.Value;
    }

    /// <summary>
    /// Registers a new application user.
    /// </summary>
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = "User with this email already exists."
            };
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            IsAdmin = false // default is standard user
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return new AuthResponse
            {
                IsSuccess = false,
                Message = $"Registration failed: {errors}"
            };
        }

        return new AuthResponse
        {
            IsSuccess = true,
            Message = "User registered successfully."
        };
    }

    /// <summary>
    /// Authenticates credentials and issues a signed JWT token.
    /// </summary>
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            return new AuthResponse
            {
                IsSuccess = false,
                Message = "Invalid email or password."
            };
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new("fullName", user.FullName),
            new("isAdmin", user.IsAdmin.ToString().ToLower())
        };

        // Add standard Role claim
        claims.Add(new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User"));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return new AuthResponse
        {
            IsSuccess = true,
            Message = "Login successful.",
            Token = tokenString,
            Expiration = tokenDescriptor.Expires
        };
    }
}
