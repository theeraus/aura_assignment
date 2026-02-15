using FluentValidation;
using ClinicPOS.Application.Patients.Commands;

namespace ClinicPOS.Application.Patients.Validators;

public class UpdatePatientValidator : AbstractValidator<UpdatePatientCommand>
{
    public UpdatePatientValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Patient ID is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(200);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20)
            .Matches(@"^[\d\-\+\(\)\s]+$").WithMessage("Phone number format is invalid.");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("Branch is required.");
    }
}
