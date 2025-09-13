using FluentValidation;
using ADOTTA.Backend.Shared.DTOs.Timesheets;

namespace ADOTTA.Backend.Shared.Validators;

public class CreateTimesheetDtoValidator : AbstractValidator<CreateTimesheetDto>
{
    public CreateTimesheetDtoValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("Project ID must be greater than 0");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Date cannot be in the future");

        RuleFor(x => x.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than 0")
            .LessThanOrEqualTo(24).WithMessage("Hours cannot exceed 24 per day");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid timesheet category");
    }
}

public class UpdateTimesheetDtoValidator : AbstractValidator<UpdateTimesheetDto>
{
    public UpdateTimesheetDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Timesheet ID must be greater than 0");

        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User ID must be greater than 0");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("Project ID must be greater than 0");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Date cannot be in the future");

        RuleFor(x => x.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than 0")
            .LessThanOrEqualTo(24).WithMessage("Hours cannot exceed 24 per day");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid timesheet category");
    }
}

public class ApproveTimesheetDtoValidator : AbstractValidator<ApproveTimesheetDto>
{
    public ApproveTimesheetDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Timesheet ID must be greater than 0");

        // ApprovedBy validation would need to be implemented based on actual DTO structure

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters");
    }
}
