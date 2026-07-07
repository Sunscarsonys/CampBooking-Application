namespace CampBooking.Application.Features.Ratings.DTOs;

public class AddRatingRequest
{
    public int CampId { get; set; }

    public int Stars { get; set; }

    public string? Review { get; set; }
}
