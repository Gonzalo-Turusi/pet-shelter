using FluentValidation;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Validators;

public class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequest>
{
    public ChangeStatusRequestValidator()
    {
        RuleFor(x => x.Type).NotEmpty().Must(t => t is "Shelter" or "Adopted" or "ExternalOwned" or "Deceased")
            .WithMessage("Status type must be Shelter, Adopted, ExternalOwned, or Deceased");
        RuleFor(x => x.OwnerId).NotEmpty().When(x => x.Type is "Adopted" or "ExternalOwned");
        RuleFor(x => x.AdoptedAt).NotEmpty().When(x => x.Type == "Adopted");
        RuleFor(x => x.DeceasedAt).NotEmpty().When(x => x.Type == "Deceased");
        RuleFor(x => x.EnteredAt).NotEmpty().When(x => x.Type == "Shelter");
    }
}
