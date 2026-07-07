using CampBooking.Domain.Common;

namespace CampBooking.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public decimal DiscountAmount { get; set; }

    public int MinimumStayNights { get; set; }

    public bool IsActive { get; set; } = true;
}
