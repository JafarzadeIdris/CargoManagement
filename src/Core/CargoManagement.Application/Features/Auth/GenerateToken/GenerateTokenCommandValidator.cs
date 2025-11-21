using FluentValidation;

namespace CargoManagement.Application.Features.Auth.GenerateToken
{
    public class GenerateTokenCommandValidator : AbstractValidator<GenerateTokenCommand>
    {
        public GenerateTokenCommandValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty()
                .WithMessage("ClientId name cannot be empty.");

            RuleFor(x => x.ClientSecret)
                .NotEmpty()
                .WithMessage("ClientSecret name cannot be empty.");
        }
    }
}