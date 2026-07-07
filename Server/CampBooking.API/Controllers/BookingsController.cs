using System.Security.Claims;
using CampBooking.Application.Features.Bookings.DTOs;
using CampBooking.Application.Features.Bookings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Creates a booking for the authenticated user.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User is not authenticated." });
        }

        var booking = await _bookingService.CreateBookingAsync(request, userId);
        if (booking == null)
        {
            return BadRequest(new { message = "Failed to create booking." });
        }

        return CreatedAtAction(nameof(GetByReference), new { reference = booking.BookingReference }, booking);
    }

    /// <summary>
    /// Returns a booking by its public reference code.
    /// </summary>
    [HttpGet("{reference}")]
    public async Task<IActionResult> GetByReference(string reference)
    {
        var booking = await _bookingService.GetBookingByReferenceAsync(reference);
        if (booking == null)
        {
            return NotFound(new { message = "Booking not found." });
        }

        return Ok(booking);
    }

    /// <summary>
    /// Cancels a booking when cancellation rules are satisfied.
    /// </summary>
    [HttpPut("{reference}/cancel")]
    public async Task<IActionResult> Cancel(string reference)
    {
        var success = await _bookingService.CancelBookingAsync(reference);
        if (!success)
        {
            return BadRequest(new { message = "Could not cancel the booking." });
        }

        return Ok(new { message = "Booking has been successfully cancelled." });
    }

    /// <summary>
    /// Returns bookings for the authenticated user.
    /// </summary>
    [HttpGet("user")]
    [Authorize]
    public async Task<IActionResult> GetUserBookings()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User is not authenticated." });
        }

        var bookings = await _bookingService.GetUserBookingsAsync(userId);
        return Ok(bookings);
    }

    /// <summary>
    /// Returns all bookings for admin users.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var bookings = await _bookingService.GetAllBookingsAsync();
        return Ok(bookings);
    }
}
