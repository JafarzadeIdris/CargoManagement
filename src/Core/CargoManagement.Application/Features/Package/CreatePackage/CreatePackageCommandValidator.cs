using FluentValidation;

namespace CargoManagement.Application.Features.Package.CreatePackage
{
    public class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
    {
        public CreatePackageCommandValidator()
        {
            RuleFor(x => x.Weight)
               .GreaterThan(0)
               .WithMessage("Weight must be greater than zero.");

            RuleFor(x => x.Length)
                .GreaterThan(0)
                .WithMessage("Length must be greater than zero.");

            RuleFor(x => x.Width)
                .GreaterThan(0)
                .WithMessage("Width must be greater than zero.");

            RuleFor(x => x.Height)
                .GreaterThan(0)
                .WithMessage("Height must be greater than zero.");

            RuleFor(x => x.SenderName)
                .NotEmpty().WithMessage("Sender name cannot be empty.")
                .MaximumLength(200).WithMessage("Sender name must not exceed 200 characters.");

            RuleFor(x => x.ReceiverName)
                .NotEmpty().WithMessage("Receiver name cannot be empty.")
                .MaximumLength(200).WithMessage("Receiver name must not exceed 200 characters.");

            RuleFor(x => x.ReceiverAddress)
                .NotEmpty().WithMessage("Receiver address cannot be empty.")
                .MaximumLength(500).WithMessage("Receiver address must not exceed 500 characters.");

        }
    }
}
