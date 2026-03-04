using FluentValidation;
using ShelterAdoption.Domain;

namespace ShelterAdoption.Application.CompleteAdoption;

public class CompleteAdoptionValidator : AbstractValidator<CompleteAdoptionCommand>
{
    public CompleteAdoptionValidator(IAdoptableAnimalViewRepository adoptableViewRepository)
    {
        RuleFor(x => x.AnimalId).NotEmpty();
        RuleFor(x => x.PersonId).NotEmpty();

        RuleFor(x => x.AnimalId)
            .MustAsync(async (animalId, ct) =>
            {
                var view = await adoptableViewRepository.GetByAnimalIdAsync(animalId, ct);
                return AdoptionEligibility.CanBeAdopted(view?.BirthDate, DateTime.UtcNow);
            })
            .WithMessage("Animals younger than 3 months cannot be adopted.");
    }
}
