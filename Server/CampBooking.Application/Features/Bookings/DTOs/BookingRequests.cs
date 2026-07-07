namespace CampBooking.Application.Features.Bookings.DTOs;

public class CreateBookingRequest
{
    public int CampId { get; set; }

    public DateOnly CheckInDate { get; set; }

    public DateOnly CheckOutDate { get; set; }

    public string BillingAddress { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string? CouponCode { get; set; }
}
