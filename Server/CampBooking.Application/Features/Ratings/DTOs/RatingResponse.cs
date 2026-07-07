namespace CampBooking.Application.Features.Ratings.DTOs;

public class RatingResponse
{
    public int Id { get; set; }

    public int CampId { get; set; }

    public string CampName { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string UserFullName { get; set; } = string.Empty;

    public int Stars { get; set; }

    public string? Review { get; set; }

    public DateTime CreatedAt { get; set; }
}
