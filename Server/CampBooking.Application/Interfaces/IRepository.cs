using CampBooking.Domain.Entities;

namespace CampBooking.Application.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync();
}

public interface ICampRepository : IRepository<Camp>
{
    Task<(IEnumerable<Camp> Camps, int TotalCount)> SearchCampsAsync(
        DateOnly checkIn,
        DateOnly checkOut,
        int? capacity,
        int page,
        int pageSize);
}

public interface IBookingRepository : IRepository<Booking>
{
    Task<Booking?> GetByReferenceAsync(string reference);
    Task<IEnumerable<Booking>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Booking>> GetAllBookingsAsync();
    Task<bool> HasOverlapAsync(int campId, DateOnly checkIn, DateOnly checkOut);
}

public interface ICouponRepository : IRepository<Coupon>
{
    Task<Coupon?> GetByCodeAsync(string code);
}

public interface IRatingRepository : IRepository<Rating>
{
    Task<IEnumerable<Rating>> GetByCampIdAsync(int campId);
    Task<Rating?> GetByUserAndCampAsync(string userId, int campId);
    Task<IEnumerable<Rating>> GetByUserIdAsync(string userId);
    Task<bool> HasCompletedStayAsync(string userId, int campId, DateOnly today);
    Task<double> GetAverageRatingAsync(int campId);
    Task<int> GetRatingCountAsync(int campId);
}
