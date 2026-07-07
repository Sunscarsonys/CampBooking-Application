using FluentValidation;
using CampBooking.Application.Features.Ratings.DTOs;

namespace CampBooking.Application.Features.Ratings.Validators;

public class AddRatingRequestValidator : AbstractValidator<AddRatingRequest>
{
    public AddRatingRequestValidator()
    {
        RuleFor(x => x.CampId)
            .GreaterThan(0).WithMessage("Camp Id must be valid.");

        RuleFor(x => x.Stars)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5 stars.");

        RuleFor(x => x.Review)
            .MaximumLength(1000).WithMessage("Review must not exceed 1000 characters.");
    }
}
