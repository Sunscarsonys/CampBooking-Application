using CampBooking.Application.Features.Bookings.DTOs;

namespace CampBooking.Application.Features.Bookings.Services;

public interface IBookingService
{
    Task<BookingResponse?> CreateBookingAsync(CreateBookingRequest request, string userId);

    Task<BookingResponse?> GetBookingByReferenceAsync(string reference);

    Task<bool> CancelBookingAsync(string reference);

    Task<IEnumerable<BookingResponse>> GetUserBookingsAsync(string userId);

    Task<IEnumerable<BookingResponse>> GetAllBookingsAsync();
}
