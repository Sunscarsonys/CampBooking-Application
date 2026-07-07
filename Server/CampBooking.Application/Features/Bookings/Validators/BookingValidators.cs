using FluentValidation;
using CampBooking.Application.Features.Bookings.DTOs;

namespace CampBooking.Application.Features.Bookings.Validators;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.CampId)
            .GreaterThan(0).WithMessage("Camp Id must be valid.");

        RuleFor(x => x.CheckInDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Check-in date cannot be in the past.");

        RuleFor(x => x.CheckOutDate)
            .GreaterThan(x => x.CheckInDate)
            .WithMessage("Check-out date must be after the check-in date.");

        RuleFor(x => x.BillingAddress)
            .NotEmpty().WithMessage("Billing Address is required.")
            .MaximumLength(500).WithMessage("Billing Address must not exceed 500 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(15).WithMessage("Phone number must not exceed 15 characters.");
    }
}
