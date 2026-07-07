using CampBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using CampBooking.Domain.Entities;

namespace CampBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CouponsController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Validates an active coupon code and returns discount details.
    /// </summary>
    [HttpGet("validate/{code}")]
    public async Task<IActionResult> Validate(string code)
    {
        var coupon = await _context.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code.ToUpper() == code.ToUpper() && c.IsActive);

        if (coupon == null)
        {
            return NotFound(new { message = "Invalid or expired coupon code." });
        }

        return Ok(new
        {
            code = coupon.Code,
            discountAmount = coupon.DiscountAmount,
            minimumStayNights = coupon.MinimumStayNights
        });
    }

    /// <summary>
    /// Returns all coupons for admin users.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var coupons = await _context.Coupons.AsNoTracking().ToListAsync();
        return Ok(coupons);
    }

    /// <summary>
    /// Creates a new coupon for admin users.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCouponRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new { message = "Coupon code is required." });
        }

        if (await _context.Coupons.AnyAsync(c => c.Code.ToUpper() == request.Code.ToUpper()))
        {
            return BadRequest(new { message = "A coupon with this code already exists." });
        }

        var coupon = new Coupon
        {
            Code = request.Code.ToUpper(),
            DiscountAmount = request.DiscountAmount,
            MinimumStayNights = request.MinimumStayNights,
            IsActive = true
        };

        _context.Coupons.Add(coupon);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Validate), new { code = coupon.Code }, coupon);
    }
}

public record CreateCouponRequest(string Code, decimal DiscountAmount, int MinimumStayNights);
