using FluentValidation;
using GaneshFestivalAPI.DTOs.Mandals;

namespace GaneshFestivalAPI.Validators;

public class MandalCreateRequestValidator : AbstractValidator<MandalCreateRequest>
{
    public MandalCreateRequestValidator()
    {
        RuleFor(x => x.MandalName)
            .NotEmpty().WithMessage("Mandal name is required")
            .MinimumLength(3).WithMessage("Mandal name must be at least 3 characters")
            .MaximumLength(200).WithMessage("Mandal name cannot exceed 200 characters");

        RuleFor(x => x.Area)
            .NotEmpty().WithMessage("Area is required")
            .MinimumLength(2).WithMessage("Area must be at least 2 characters")
            .MaximumLength(100).WithMessage("Area cannot exceed 100 characters");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MinimumLength(10).WithMessage("Address must be at least 10 characters")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters")
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters");

        RuleFor(x => x.Events)
            .Must(events => events == null || events.Count <= 10)
            .WithMessage("Maximum 10 events allowed");

        When(x => x.Events != null, () =>
        {
            RuleForEach(x => x.Events).SetValidator(new EventRequestValidator());
        });
    }
}

public class EventRequestValidator : AbstractValidator<EventRequest>
{
    public EventRequestValidator()
    {
        RuleFor(x => x.EventName)
            .NotEmpty().WithMessage("Event name is required")
            .MaximumLength(200).WithMessage("Event name cannot exceed 200 characters");

        RuleFor(x => x.EventDate)
            .NotEmpty().WithMessage("Event date is required")
            .GreaterThan(DateTime.UtcNow.AddDays(-1)).WithMessage("Event date must be in the future");

        RuleFor(x => x.EventDescription)
            .NotEmpty().WithMessage("Event description is required")
            .MaximumLength(1000).WithMessage("Event description cannot exceed 1000 characters");
    }
} 