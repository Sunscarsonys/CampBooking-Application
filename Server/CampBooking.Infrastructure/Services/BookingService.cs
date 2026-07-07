using AutoMapper;
using CampBooking.Application.Common.Exceptions;
using CampBooking.Application.Features.Bookings.DTOs;
using CampBooking.Application.Features.Bookings.Services;
using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;
using CampBooking.Domain.Enums;

namespace CampBooking.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ICampRepository _campRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IRatingRepository _ratingRepository;
    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookingRepository,
        ICampRepository campRepository,
        ICouponRepository couponRepository,
        IRatingRepository ratingRepository,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _campRepository = campRepository;
        _couponRepository = couponRepository;
        _ratingRepository = ratingRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates a booking, applying overlap checks and pricing rules.
    /// </summary>
    public async Task<BookingResponse?> CreateBookingAsync(CreateBookingRequest request, string userId)
    {
        var camp = await _campRepository.GetByIdAsync(request.CampId);
        if (camp == null)
        {
            throw new NotFoundException("Camp not found.");
        }

        // Overlap Check
        var hasOverlap = await _bookingRepository.HasOverlapAsync(request.CampId, request.CheckInDate, request.CheckOutDate);
        if (hasOverlap)
        {
            throw new BadRequestException("The camp is already booked for the selected dates.");
        }

        // Stay Duration
        var totalNights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;
        if (totalNights <= 0)
        {
            throw new BadRequestException("Check-out date must be after check-in date.");
        }

        // Pricing Calculations
        decimal baseAmount = 0;
        decimal weekendSurcharge = 0;
        decimal discountAmount = 0;

        for (int i = 0; i < totalNights; i++)
        {
            var date = request.CheckInDate.AddDays(i);
            var dayOfWeek = date.ToDateTime(TimeOnly.MinValue).DayOfWeek;

            baseAmount += camp.PricePerNight;

            if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
            {
                weekendSurcharge += camp.PricePerNight * 0.20m;
            }
        }

        // Coupon Validation
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var coupon = await _couponRepository.GetByCodeAsync(request.CouponCode);
            if (coupon == null)
            {
                throw new BadRequestException("Invalid or inactive coupon code.");
            }

            if (totalNights < coupon.MinimumStayNights)
            {
                throw new BadRequestException($"Coupon requires a minimum stay of {coupon.MinimumStayNights} nights.");
            }

            discountAmount = coupon.DiscountAmount;
        }

        var totalAmount = Math.Max(0, baseAmount + weekendSurcharge - discountAmount);
        var bookingReference = await GenerateBookingReferenceAsync();

        var booking = new Booking
        {
            BookingReference = bookingReference,
            CampId = request.CampId,
            UserId = userId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            TotalAmount = totalAmount,
            BillingAddress = request.BillingAddress,
            PhoneNumber = request.PhoneNumber,
            Status = BookingStatus.Confirmed
        };

        await _bookingRepository.AddAsync(booking);
        await _bookingRepository.SaveChangesAsync();

        // Reload to load navigation properties for mapping
        var savedBooking = await _bookingRepository.GetByReferenceAsync(bookingReference);
        
        var response = _mapper.Map<BookingResponse>(savedBooking);
        response.BaseAmount = baseAmount;
        response.WeekendSurcharge = weekendSurcharge;
        response.DiscountAmount = discountAmount;

        return response;
    }

    /// <summary>
    /// Returns booking details and computed pricing breakdown by reference.
    /// </summary>
    public async Task<BookingResponse?> GetBookingByReferenceAsync(string reference)
    {
        var booking = await _bookingRepository.GetByReferenceAsync(reference);
        if (booking == null) return null;

        var totalNights = booking.CheckOutDate.DayNumber - booking.CheckInDate.DayNumber;
        decimal baseAmount = 0;
        decimal weekendSurcharge = 0;

        for (int i = 0; i < totalNights; i++)
        {
            var date = booking.CheckInDate.AddDays(i);
            var dayOfWeek = date.ToDateTime(TimeOnly.MinValue).DayOfWeek;

            baseAmount += booking.Camp.PricePerNight;

            if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
            {
                weekendSurcharge += booking.Camp.PricePerNight * 0.20m;
            }
        }

        decimal discountAmount = Math.Max(0, baseAmount + weekendSurcharge - booking.TotalAmount);

        var response = _mapper.Map<BookingResponse>(booking);
        response.BaseAmount = baseAmount;
        response.WeekendSurcharge = weekendSurcharge;
        response.DiscountAmount = discountAmount;

        var rating = await _ratingRepository.GetByUserAndCampAsync(booking.UserId, booking.CampId);
        if (rating != null)
        {
            response.RatingStars = rating.Stars;
            response.RatingReview = rating.Review;
        }

        return response;
    }

    /// <summary>
    /// Cancels a future booking when it is still active.
    /// </summary>
    public async Task<bool> CancelBookingAsync(string reference)
    {
        var booking = await _bookingRepository.GetByReferenceAsync(reference);
        if (booking == null)
        {
            throw new NotFoundException("Booking not found.");
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new BadRequestException("Booking is already cancelled.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (booking.CheckInDate <= today)
        {
            throw new BadRequestException("Only future bookings can be cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;

        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Returns bookings for a specific user with derived pricing fields.
    /// </summary>
    public async Task<IEnumerable<BookingResponse>> GetUserBookingsAsync(string userId)
    {
        var bookings = await _bookingRepository.GetByUserIdAsync(userId);
        var responses = new List<BookingResponse>();

        foreach (var booking in bookings)
        {
            var totalNights = booking.CheckOutDate.DayNumber - booking.CheckInDate.DayNumber;
            decimal baseAmount = 0;
            decimal weekendSurcharge = 0;

            for (int i = 0; i < totalNights; i++)
            {
                var date = booking.CheckInDate.AddDays(i);
                var dayOfWeek = date.ToDateTime(TimeOnly.MinValue).DayOfWeek;

                baseAmount += booking.Camp.PricePerNight;

                if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
                {
                    weekendSurcharge += booking.Camp.PricePerNight * 0.20m;
                }
            }

            decimal discountAmount = Math.Max(0, baseAmount + weekendSurcharge - booking.TotalAmount);

            var res = _mapper.Map<BookingResponse>(booking);
            res.BaseAmount = baseAmount;
            res.WeekendSurcharge = weekendSurcharge;
            res.DiscountAmount = discountAmount;

            var rating = await _ratingRepository.GetByUserAndCampAsync(booking.UserId, booking.CampId);
            if (rating != null)
            {
                res.RatingStars = rating.Stars;
                res.RatingReview = rating.Review;
            }

            responses.Add(res);
        }

        return responses;
    }

    /// <summary>
    /// Returns all bookings with derived pricing fields for admin use.
    /// </summary>
    public async Task<IEnumerable<BookingResponse>> GetAllBookingsAsync()
    {
        var bookings = await _bookingRepository.GetAllBookingsAsync();
        var responses = new List<BookingResponse>();

        foreach (var booking in bookings)
        {
            var totalNights = booking.CheckOutDate.DayNumber - booking.CheckInDate.DayNumber;
            decimal baseAmount = 0;
            decimal weekendSurcharge = 0;

            for (int i = 0; i < totalNights; i++)
            {
                var date = booking.CheckInDate.AddDays(i);
                var dayOfWeek = date.ToDateTime(TimeOnly.MinValue).DayOfWeek;

                baseAmount += booking.Camp.PricePerNight;

                if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
                {
                    weekendSurcharge += booking.Camp.PricePerNight * 0.20m;
                }
            }

            decimal discountAmount = Math.Max(0, baseAmount + weekendSurcharge - booking.TotalAmount);

            var res = _mapper.Map<BookingResponse>(booking);
            res.BaseAmount = baseAmount;
            res.WeekendSurcharge = weekendSurcharge;
            res.DiscountAmount = discountAmount;

            var rating = await _ratingRepository.GetByUserAndCampAsync(booking.UserId, booking.CampId);
            if (rating != null)
            {
                res.RatingStars = rating.Stars;
                res.RatingReview = rating.Review;
            }

            responses.Add(res);
        }

        return responses;
    }

    /// <summary>
    /// Generates a unique public booking reference.
    /// </summary>
    private async Task<string> GenerateBookingReferenceAsync()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        while (true)
        {
            var reference = new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            var existing = await _bookingRepository.GetByReferenceAsync(reference);
            if (existing == null)
            {
                return reference;
            }
        }
    }
}
