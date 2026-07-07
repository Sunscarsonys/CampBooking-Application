using System.Security.Claims;
using CampBooking.Application.Features.Ratings.DTOs;
using CampBooking.Application.Features.Ratings.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RatingsController : ControllerBase
{
    private readonly IRatingService _ratingService;

    public RatingsController(IRatingService ratingService)
    {
        _ratingService = ratingService;
    }

    /// <summary>
    /// Creates or updates a rating for a camp by the authenticated user.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddOrUpdate([FromBody] AddRatingRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User is not authenticated." });
        }

        var rating = await _ratingService.AddOrUpdateRatingAsync(request, userId);
        return Ok(rating);
    }

    /// <summary>
    /// Returns all ratings for a given camp.
    /// </summary>
    [HttpGet("camp/{campId:int}")]
    public async Task<IActionResult> GetCampRatings(int campId)
    {
        var ratings = await _ratingService.GetCampRatingsAsync(campId);
        return Ok(ratings);
    }

    /// <summary>
    /// Returns ratings submitted by the authenticated user.
    /// </summary>
    [HttpGet("user")]
    [Authorize]
    public async Task<IActionResult> GetUserRatings()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User is not authenticated." });
        }

        var ratings = await _ratingService.GetUserRatingsAsync(userId);
        return Ok(ratings);
    }
}
