using CampBooking.Domain.Common;

namespace CampBooking.Domain.Entities;

public class Rating : BaseEntity
{
    public int CampId { get; set; }

    public Camp Camp { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public int Stars { get; set; }

    public string? Review { get; set; }
}