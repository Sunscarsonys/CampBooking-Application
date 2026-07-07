using CampBooking.Application.Common;
using CampBooking.Application.Features.Authentication.Services;
using CampBooking.Application.Features.Camps.Services;
using CampBooking.Application.Features.Bookings.Services;
using CampBooking.Application.Features.Ratings.Services;
using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;
using CampBooking.Infrastructure.Data;
using CampBooking.Infrastructure.Identity;
using CampBooking.Infrastructure.Repositories;
using CampBooking.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampBooking.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers infrastructure dependencies, persistence, identity, and application services.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        
        // Register Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICampRepository, CampRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IRatingRepository, RatingRepository>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(CampBooking.Application.Common.Mappings.MappingProfile).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICampService, CampService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IRatingService, RatingService>();

        return services;
    }
}


