using AutoMapper;
using CampBooking.Application.Common.Exceptions;
using CampBooking.Application.Features.Ratings.DTOs;
using CampBooking.Application.Features.Ratings.Services;
using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;

namespace CampBooking.Infrastructure.Services;

public class RatingService : IRatingService
{
    private readonly IRatingRepository _ratingRepository;
    private readonly ICampRepository _campRepository;
    private readonly IMapper _mapper;

    public RatingService(
        IRatingRepository ratingRepository,
        ICampRepository campRepository,
        IMapper mapper)
    {
        _ratingRepository = ratingRepository;
        _campRepository = campRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates or updates a user rating after validating stay eligibility.
    /// </summary>
    public async Task<RatingResponse> AddOrUpdateRatingAsync(AddRatingRequest request, string userId)
    {
        var camp = await _campRepository.GetByIdAsync(request.CampId);
        if (camp == null)
        {
            throw new NotFoundException("Camp not found.");
        }

        // Rule: User must have a completed, non-cancelled stay (CheckOutDate <= today)
        var today = DateOnly.FromDateTime(DateTime.Today);
        var hasCompletedStay = await _ratingRepository.HasCompletedStayAsync(userId, request.CampId, today);

        if (!hasCompletedStay)
        {
            throw new BadRequestException("You can only rate a camp after completing a stay.");
        }

        var rating = await _ratingRepository.GetByUserAndCampAsync(userId, request.CampId);
        if (rating == null)
        {
            rating = new Rating
            {
                CampId = request.CampId,
                UserId = userId,
                Stars = request.Stars,
                Review = request.Review
            };
            await _ratingRepository.AddAsync(rating);
        }
        else
        {
            rating.Stars = request.Stars;
            rating.Review = request.Review;
            rating.UpdatedAt = DateTime.UtcNow;
            _ratingRepository.Update(rating);
        }

        await _ratingRepository.SaveChangesAsync();

        // Reload to load navigation properties
        var savedRating = await _ratingRepository.GetByUserAndCampAsync(userId, request.CampId);

        return _mapper.Map<RatingResponse>(savedRating);
    }

    /// <summary>
    /// Returns all ratings submitted for a camp.
    /// </summary>
    public async Task<IEnumerable<RatingResponse>> GetCampRatingsAsync(int campId)
    {
        var ratings = await _ratingRepository.GetByCampIdAsync(campId);
        return _mapper.Map<IEnumerable<RatingResponse>>(ratings);
    }

    /// <summary>
    /// Returns all ratings created by a user.
    /// </summary>
    public async Task<IEnumerable<RatingResponse>> GetUserRatingsAsync(string userId)
    {
        var ratings = await _ratingRepository.GetByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<RatingResponse>>(ratings);
    }
}
