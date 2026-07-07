using CampBooking.Domain.Common;
using CampBooking.Domain.Enums;

namespace CampBooking.Domain.Entities;

public class Booking : BaseEntity
{
    public string BookingReference { get; set; } = string.Empty;

    public int CampId { get; set; }

    public Camp Camp { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public DateOnly CheckInDate { get; set; }

    public DateOnly CheckOutDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string BillingAddress { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
}