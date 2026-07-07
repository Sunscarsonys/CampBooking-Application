using AutoMapper;
using CampBooking.Application.Features.Bookings.DTOs;
using CampBooking.Application.Features.Camps.DTOs;
using CampBooking.Application.Features.Ratings.DTOs;
using CampBooking.Domain.Entities;

namespace CampBooking.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Camp Mappings
        CreateMap<Camp, CampResponse>()
            .ForMember(dest => dest.AverageRating, opt => opt.Ignore())
            .ForMember(dest => dest.RatingCount, opt => opt.Ignore());

        CreateMap<CreateCampRequest, Camp>();
        CreateMap<UpdateCampRequest, Camp>();

        // Booking Mappings
        CreateMap<Booking, BookingResponse>()
            .ForMember(dest => dest.CampName, opt => opt.MapFrom(src => src.Camp != null ? src.Camp.Name : string.Empty))
            .ForMember(dest => dest.PricePerNight, opt => opt.MapFrom(src => src.Camp != null ? src.Camp.PricePerNight : 0m))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
            .ForMember(dest => dest.BaseAmount, opt => opt.Ignore())
            .ForMember(dest => dest.WeekendSurcharge, opt => opt.Ignore())
            .ForMember(dest => dest.DiscountAmount, opt => opt.Ignore());

        // Rating Mappings
        CreateMap<Rating, RatingResponse>()
            .ForMember(dest => dest.CampName, opt => opt.MapFrom(src => src.Camp != null ? src.Camp.Name : string.Empty))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty));
    }
}
