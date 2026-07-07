namespace CampBooking.Application.Features.Camps.DTOs;

public class CampResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public decimal PricePerNight { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public double AverageRating { get; set; }

    public int RatingCount { get; set; }
}
