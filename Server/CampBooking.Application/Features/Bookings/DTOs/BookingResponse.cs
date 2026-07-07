namespace CampBooking.Application.Features.Bookings.DTOs;

public class BookingResponse
{
    public int Id { get; set; }

    public string BookingReference { get; set; } = string.Empty;

    public int CampId { get; set; }

    public string CampName { get; set; } = string.Empty;

    public decimal PricePerNight { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string UserFullName { get; set; } = string.Empty;

    public DateOnly CheckInDate { get; set; }

    public DateOnly CheckOutDate { get; set; }

    public decimal BaseAmount { get; set; }

    public decimal WeekendSurcharge { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string BillingAddress { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int? RatingStars { get; set; }

    public string? RatingReview { get; set; }

    public DateTime CreatedAt { get; set; }
}
