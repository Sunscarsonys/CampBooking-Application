using CampBooking.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CampBooking.Infrastructure.Data;

public static class DbInitializer
{
    /// <summary>
    /// Applies migrations and seeds baseline data required for local and demo environments.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure database is created and up to date
        await context.Database.MigrateAsync();

        // Seed Coupons
        if (!await context.Coupons.AnyAsync())
        {
            var coupons = new List<Coupon>
            {
                new() { Code = "CAMP20", DiscountAmount = 20m, MinimumStayNights = 2, IsActive = true },
                new() { Code = "SUMMER50", DiscountAmount = 50m, MinimumStayNights = 3, IsActive = true }
            };

            await context.Coupons.AddRangeAsync(coupons);
            await context.SaveChangesAsync();
        }

        // Seed Users
        var adminEmail = "admin@campbooking.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Admin",
                IsAdmin = true,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin@123");
        }

        var testUserEmail = "user@campbooking.com";
        var testUser = await userManager.FindByEmailAsync(testUserEmail);
        if (testUser == null)
        {
            testUser = new ApplicationUser
            {
                UserName = testUserEmail,
                Email = testUserEmail,
                FullName = "John Doe",
                IsAdmin = false,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(testUser, "User@123");
        }

        // Seed Camps
        if (!await context.Camps.AnyAsync())
        {
            var camps = new List<Camp>
            {
                new()
                {
                    Name = "Pine Crest Retreat",
                    Description = "Nestled high up in Yosemite among towering pines. Perfect for small families seeking scenic trails and campfire stories.",
                    Location = "Yosemite Valley, CA",
                    Capacity = 4,
                    PricePerNight = 120.00m,
                    ImageUrl = "https://images.unsplash.com/photo-1504280390367-361c6d9f38f4"
                },
                new()
                {
                    Name = "Lakeview Shelter",
                    Description = "Wake up to stunning sunrises over Lake Tahoe. Features standard picnic setup, direct water access, and gorgeous waterside scenery.",
                    Location = "Lake Tahoe, CA",
                    Capacity = 2,
                    PricePerNight = 80.00m,
                    ImageUrl = "https://images.unsplash.com/photo-1523987355523-c7b5b0dd90a7"
                },
                new()
                {
                    Name = "Summit Wilderness Dome",
                    Description = "High-altitude dome overlooking mountain ranges. Ideal for group excursions, stargazer clubs, and peak baggers.",
                    Location = "Rocky Mountains, CO",
                    Capacity = 8,
                    PricePerNight = 250.00m,
                    ImageUrl = "https://images.unsplash.com/photo-1510312305653-8ed496efae75"
                },
                new()
                {
                    Name = "Forest Haven Site",
                    Description = "A quiet, secluded clearing deep in redwood country. Perfect for solo backpackers wishing to escape modern distractions.",
                    Location = "Redwood National Park, CA",
                    Capacity = 1,
                    PricePerNight = 45.00m,
                    ImageUrl = "https://images.unsplash.com/photo-1478131143081-80f7f84ca84d"
                }
            };

            await context.Camps.AddRangeAsync(camps);
            await context.SaveChangesAsync();
        }

        // Seed Bookings for test user
        if (testUser != null && !await context.Bookings.AnyAsync(b => b.BookingReference == "UPCOMING"))
        {
            var firstCamp = await context.Camps.FirstOrDefaultAsync();
            var secondCamp = await context.Camps.Skip(1).FirstOrDefaultAsync();

            if (firstCamp != null && secondCamp != null)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var bookings = new List<Booking>
                {
                    new()
                    {
                        BookingReference = "UPCOMING",
                        CampId = firstCamp.Id,
                        UserId = testUser.Id,
                        CheckInDate = today.AddDays(5),
                        CheckOutDate = today.AddDays(10),
                        TotalAmount = firstCamp.PricePerNight * 5,
                        BillingAddress = "123 Adventure Lane, Seattle, WA",
                        PhoneNumber = "555-0199",
                        Status = CampBooking.Domain.Enums.BookingStatus.Confirmed
                    },
                    new()
                    {
                        BookingReference = "HISTORY1",
                        CampId = secondCamp.Id,
                        UserId = testUser.Id,
                        CheckInDate = today.AddDays(-10),
                        CheckOutDate = today.AddDays(-5),
                        TotalAmount = secondCamp.PricePerNight * 5,
                        BillingAddress = "123 Adventure Lane, Seattle, WA",
                        PhoneNumber = "555-0199",
                        Status = CampBooking.Domain.Enums.BookingStatus.Confirmed
                    }
                };

                await context.Bookings.AddRangeAsync(bookings);
                await context.SaveChangesAsync();
            }
        }
    }
}
