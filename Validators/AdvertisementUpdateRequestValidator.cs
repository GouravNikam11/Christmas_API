using FluentValidation;
using GaneshFestivalAPI.DTOs.Advertisements;

namespace GaneshFestivalAPI.Validators;

public class AdvertisementUpdateRequestValidator : AbstractValidator<AdvertisementUpdateRequest>
{
    public AdvertisementUpdateRequestValidator()
    {
        When(x => !string.IsNullOrEmpty(x.AdvertisementName), () =>
        {
            RuleFor(x => x.AdvertisementName)
                .MinimumLength(3).WithMessage("Advertisement name must be at least 3 characters")
                .MaximumLength(200).WithMessage("Advertisement name cannot exceed 200 characters");
        });

        When(x => !string.IsNullOrEmpty(x.Address), () =>
        {
            RuleFor(x => x.Address)
                .MinimumLength(10).WithMessage("Address must be at least 10 characters")
                .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");
        });
    }
} 