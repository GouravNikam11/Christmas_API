using FluentValidation;
using GaneshFestivalAPI.DTOs.Mandals;

namespace GaneshFestivalAPI.Validators;

public class MandalUpdateRequestValidator : AbstractValidator<MandalUpdateRequest>
{
    public MandalUpdateRequestValidator()
    {
        RuleFor(x => x.MandalName)
            .MinimumLength(3).WithMessage("Mandal name must be at least 3 characters")
            .MaximumLength(200).WithMessage("Mandal name cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.MandalName));

        RuleFor(x => x.Area)
            .MinimumLength(2).WithMessage("Area must be at least 2 characters")
            .MaximumLength(100).WithMessage("Area cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Area));

        RuleFor(x => x.Address)
            .MinimumLength(10).WithMessage("Address must be at least 10 characters")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.Description)
            .MinimumLength(10).WithMessage("Description must be at least 10 characters")
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ContactNumber)
            .MaximumLength(50).WithMessage("Contact number cannot exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.ContactNumber));
    }
} 