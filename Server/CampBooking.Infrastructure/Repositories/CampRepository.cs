using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;
using CampBooking.Domain.Enums;
using CampBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampBooking.Infrastructure.Repositories;

public class CampRepository : Repository<Camp>, ICampRepository
{
    public CampRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Returns paged camps that are available for the requested period and capacity.
    /// </summary>
    public async Task<(IEnumerable<Camp> Camps, int TotalCount)> SearchCampsAsync(
        DateOnly checkIn,
        DateOnly checkOut,
        int? capacity,
        int page,
        int pageSize)
    {
        var query = _context.Camps.AsNoTracking();

        // Overlapping bookings filter
        query = query.Where(c => !_context.Bookings.Any(b =>
            b.CampId == c.Id &&
            b.Status != BookingStatus.Cancelled &&
            b.CheckInDate < checkOut &&
            b.CheckOutDate > checkIn));

        // Capacity filter
        if (capacity.HasValue && capacity.Value > 0)
        {
            query = query.Where(c => c.Capacity >= capacity.Value);
        }

        var totalCount = await query.CountAsync();

        var camps = await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (camps, totalCount);
    }
}
