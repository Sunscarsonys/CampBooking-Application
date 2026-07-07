using Microsoft.AspNetCore.Identity;

namespace CampBooking.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}