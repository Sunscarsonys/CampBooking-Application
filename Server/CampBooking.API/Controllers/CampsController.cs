using CampBooking.Application.Features.Camps.DTOs;
using CampBooking.Application.Features.Camps.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CampsController : ControllerBase
{
    private readonly ICampService _campService;

    public CampsController(ICampService campService)
    {
        _campService = campService;
    }

    /// <summary>
    /// Returns camps that are available for the requested date range and capacity.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] DateOnly? checkIn,
        [FromQuery] DateOnly? checkOut,
        [FromQuery] int? capacity,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        // Default values: Check-in is today, Check-out is tomorrow, capacity is null (any)
        var effectiveCheckIn = checkIn ?? DateOnly.FromDateTime(DateTime.Today);
        var effectiveCheckOut = checkOut ?? effectiveCheckIn.AddDays(1);

        if (effectiveCheckOut <= effectiveCheckIn)
        {
            return BadRequest(new { message = "Check-out date must be after check-in date." });
        }

        var (camps, totalCount) = await _campService.SearchCampsAsync(effectiveCheckIn, effectiveCheckOut, capacity, page, pageSize);
        
        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            checkIn = effectiveCheckIn,
            checkOut = effectiveCheckOut,
            camps
        });
    }

    /// <summary>
    /// Returns details for a single camp.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var camp = await _campService.GetCampByIdAsync(id);
        if (camp == null)
        {
            return NotFound(new { message = "Camp not found." });
        }

        return Ok(camp);
    }

    /// <summary>
    /// Returns all camps for admin management screens.
    /// </summary>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllForAdmin()
    {
        var camps = await _campService.GetAllCampsAsync();
        return Ok(camps);
    }

    /// <summary>
    /// Creates a new camp listing.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCampRequest request)
    {
        var camp = await _campService.CreateCampAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = camp.Id }, camp);
    }

    /// <summary>
    /// Updates an existing camp listing.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCampRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest(new { message = "Route parameter ID does not match body ID." });
        }

        var camp = await _campService.UpdateCampAsync(request);
        if (camp == null)
        {
            return NotFound(new { message = "Camp not found." });
        }

        return Ok(camp);
    }

    /// <summary>
    /// Deletes a camp listing by ID.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _campService.DeleteCampAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Camp not found." });
        }

        return NoContent();
    }
}
