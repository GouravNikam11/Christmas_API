using FluentValidation;
using GaneshFestivalAPI.DTOs.Mandals;

namespace GaneshFestivalAPI.Validators;

public class MandalCreateRequestValidator : AbstractValidator<MandalCreateRequest>
{
    public MandalCreateRequestValidator()
    {
        RuleFor(x => x.MandalName)
            .NotEmpty().WithMessage("Mandal name is required")
            .Length(2, 200).WithMessage("Mandal name must be between 2 and 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(4000).WithMessage("Description cannot exceed 4000 characters");

        RuleFor(x => x.Address)
            .MaximumLength(300).WithMessage("Address cannot exceed 300 characters");

        RuleFor(x => x.Area)
            .MaximumLength(150).WithMessage("Area cannot exceed 150 characters");

        RuleFor(x => x.ContactNumber)
            .MaximumLength(50).WithMessage("Contact number cannot exceed 50 characters");

        RuleFor(x => x.CreatedBy)
            .GreaterThan(0).WithMessage("CreatedBy must be greater than 0");

        RuleForEach(x => x.Events)
            .SetValidator(new MandalEventRequestValidator())
            .When(x => x.Events != null);
    }
}

public class MandalEventRequestValidator : AbstractValidator<MandalEventRequest>
{
    public MandalEventRequestValidator()
    {
        RuleFor(x => x.EventName)
            .NotEmpty().WithMessage("Event name is required")
            .Length(2, 200).WithMessage("Event name must be between 2 and 200 characters");

        RuleFor(x => x.EventDescription)
            .MaximumLength(4000).WithMessage("Event description cannot exceed 4000 characters");
    }
} 