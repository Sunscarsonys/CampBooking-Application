using CampBooking.Application.Features.Ratings.DTOs;

namespace CampBooking.Application.Features.Ratings.Services;

public interface IRatingService
{
    Task<RatingResponse> AddOrUpdateRatingAsync(AddRatingRequest request, string userId);

    Task<IEnumerable<RatingResponse>> GetCampRatingsAsync(int campId);

    Task<IEnumerable<RatingResponse>> GetUserRatingsAsync(string userId);
}
