using AutoMapper;
using CampBooking.Application.Common.Exceptions;
using CampBooking.Application.Features.Camps.DTOs;
using CampBooking.Application.Features.Camps.Services;
using CampBooking.Application.Interfaces;
using CampBooking.Domain.Entities;

namespace CampBooking.Infrastructure.Services;

public class CampService : ICampService
{
    private readonly ICampRepository _campRepository;
    private readonly IRatingRepository _ratingRepository;
    private readonly IMapper _mapper;

    public CampService(
        ICampRepository campRepository,
        IRatingRepository ratingRepository,
        IMapper mapper)
    {
        _campRepository = campRepository;
        _ratingRepository = ratingRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Searches camps and enriches each result with rating aggregates.
    /// </summary>
    public async Task<(IEnumerable<CampResponse> Camps, int TotalCount)> SearchCampsAsync(
        DateOnly checkIn,
        DateOnly checkOut,
        int? capacity,
        int page,
        int pageSize)
    {
        var (camps, totalCount) = await _campRepository.SearchCampsAsync(checkIn, checkOut, capacity, page, pageSize);
        var responses = new List<CampResponse>();

        foreach (var camp in camps)
        {
            var averageRating = await _ratingRepository.GetAverageRatingAsync(camp.Id);
            var ratingCount = await _ratingRepository.GetRatingCountAsync(camp.Id);

            var res = _mapper.Map<CampResponse>(camp);
            res.AverageRating = averageRating;
            res.RatingCount = ratingCount;

            responses.Add(res);
        }

        return (responses, totalCount);
    }

    /// <summary>
    /// Returns a single camp with rating aggregates.
    /// </summary>
    public async Task<CampResponse?> GetCampByIdAsync(int id)
    {
        var camp = await _campRepository.GetByIdAsync(id);
        if (camp == null) return null;

        var averageRating = await _ratingRepository.GetAverageRatingAsync(id);
        var ratingCount = await _ratingRepository.GetRatingCountAsync(id);

        var response = _mapper.Map<CampResponse>(camp);
        response.AverageRating = averageRating;
        response.RatingCount = ratingCount;

        return response;
    }

    /// <summary>
    /// Returns all camps with rating aggregates for admin workflows.
    /// </summary>
    public async Task<IEnumerable<CampResponse>> GetAllCampsAsync()
    {
        var camps = await _campRepository.GetAllAsync();
        var responses = new List<CampResponse>();

        foreach (var camp in camps)
        {
            var averageRating = await _ratingRepository.GetAverageRatingAsync(camp.Id);
            var ratingCount = await _ratingRepository.GetRatingCountAsync(camp.Id);

            var response = _mapper.Map<CampResponse>(camp);
            response.AverageRating = averageRating;
            response.RatingCount = ratingCount;

            responses.Add(response);
        }

        return responses;
    }

    /// <summary>
    /// Creates a new camp listing.
    /// </summary>
    public async Task<CampResponse> CreateCampAsync(CreateCampRequest request)
    {
        var camp = _mapper.Map<Camp>(request);
        await _campRepository.AddAsync(camp);
        await _campRepository.SaveChangesAsync();

        return _mapper.Map<CampResponse>(camp);
    }

    /// <summary>
    /// Updates an existing camp listing.
    /// </summary>
    public async Task<CampResponse?> UpdateCampAsync(UpdateCampRequest request)
    {
        var camp = await _campRepository.GetByIdAsync(request.Id);
        if (camp == null)
        {
            throw new NotFoundException("Camp not found.");
        }

        _mapper.Map(request, camp);
        _campRepository.Update(camp);
        await _campRepository.SaveChangesAsync();

        var averageRating = await _ratingRepository.GetAverageRatingAsync(camp.Id);
        var ratingCount = await _ratingRepository.GetRatingCountAsync(camp.Id);

        var response = _mapper.Map<CampResponse>(camp);
        response.AverageRating = averageRating;
        response.RatingCount = ratingCount;

        return response;
    }

    /// <summary>
    /// Deletes a camp by ID.
    /// </summary>
    public async Task<bool> DeleteCampAsync(int id)
    {
        var camp = await _campRepository.GetByIdAsync(id);
        if (camp == null) return false;

        _campRepository.Delete(camp);
        await _campRepository.SaveChangesAsync();
        return true;
    }
}
