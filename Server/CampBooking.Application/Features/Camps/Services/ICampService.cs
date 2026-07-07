using CampBooking.Application.Features.Camps.DTOs;

namespace CampBooking.Application.Features.Camps.Services;

public interface ICampService
{
    Task<(IEnumerable<CampResponse> Camps, int TotalCount)> SearchCampsAsync(
        DateOnly checkIn,
        DateOnly checkOut,
        int? capacity,
        int page,
        int pageSize);

    Task<CampResponse?> GetCampByIdAsync(int id);

    Task<IEnumerable<CampResponse>> GetAllCampsAsync();

    Task<CampResponse> CreateCampAsync(CreateCampRequest request);

    Task<CampResponse?> UpdateCampAsync(UpdateCampRequest request);

    Task<bool> DeleteCampAsync(int id);
}
