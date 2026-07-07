using CampBooking.Domain.Common;

namespace CampBooking.Domain.Entities;

public class Camp : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal PricePerNight { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}