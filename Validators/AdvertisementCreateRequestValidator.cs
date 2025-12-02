using FluentValidation;
using GaneshFestivalAPI.DTOs.Advertisements;

namespace GaneshFestivalAPI.Validators;

public class AdvertisementCreateRequestValidator : AbstractValidator<AdvertisementCreateRequest>
{
    public AdvertisementCreateRequestValidator()
    {
        RuleFor(x => x.AdvertisementName)
            .NotEmpty().WithMessage("Advertisement name is required")
            .MinimumLength(3).WithMessage("Advertisement name must be at least 3 characters")
            .MaximumLength(200).WithMessage("Advertisement name cannot exceed 200 characters");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MinimumLength(10).WithMessage("Address must be at least 10 characters")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");
    }
} 