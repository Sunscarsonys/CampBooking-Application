using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;
using CampBooking.Domain.Enums;
using CampBooking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampBooking.Infrastructure.Repositories;

public class RatingRepository : Repository<Rating>, IRatingRepository
{
    public RatingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Rating>> GetByCampIdAsync(int campId)
    {
        return await _context.Ratings
            .Include(r => r.Camp)
            .Include(r => r.User)
            .Where(r => r.CampId == campId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Rating?> GetByUserAndCampAsync(string userId, int campId)
    {
        return await _context.Ratings
            .FirstOrDefaultAsync(r => r.CampId == campId && r.UserId == userId);
    }

    public async Task<IEnumerable<Rating>> GetByUserIdAsync(string userId)
    {
        return await _context.Ratings
            .Include(r => r.Camp)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> HasCompletedStayAsync(string userId, int campId, DateOnly today)
    {
        return await _context.Bookings.AnyAsync(b =>
            b.CampId == campId &&
            b.UserId == userId &&
            b.Status != BookingStatus.Cancelled &&
            b.CheckOutDate <= today);
    }

    public async Task<double> GetAverageRatingAsync(int campId)
    {
        var ratings = _context.Ratings.Where(r => r.CampId == campId);
        if (!await ratings.AnyAsync()) return 0.0;
        return await ratings.AverageAsync(r => r.Stars);
    }

    public async Task<int> GetRatingCountAsync(int campId)
    {
        return await _context.Ratings.CountAsync(r => r.CampId == campId);
    }
}
