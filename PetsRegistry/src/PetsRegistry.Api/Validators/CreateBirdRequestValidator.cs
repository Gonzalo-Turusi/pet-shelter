using FluentValidation;
using PetsRegistry.Application.Dto;
using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Api.Validators;

public class CreateBirdRequestValidator : AbstractValidator<CreateBirdRequest>
{
    public CreateBirdRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Breed).IsInEnum();
        RuleFor(x => x.BirthDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).When(x => x.BirthDate.HasValue);
        RuleFor(x => x.Microchip).SetValidator(new MicrochipRequestValidator()!).When(x => x.Microchip != null);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description != null);
        RuleFor(x => x.CageRequirements).MaximumLength(500).When(x => x.CageRequirements != null);
    }
}
