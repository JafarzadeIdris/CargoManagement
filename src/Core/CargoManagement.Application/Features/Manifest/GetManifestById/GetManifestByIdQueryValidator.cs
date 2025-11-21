using FluentValidation;

namespace CargoManagement.Application.Features.Manifest.GetManifestById
{
    public class GetManifestByIdQueryValidator : AbstractValidator<GetManifestByIdQuery>
    {
        public GetManifestByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Manifest Id is required.")
                .NotEqual(Guid.Empty).WithMessage("Manifest Id cannot be an empty Guid.");
        }
    }
}
