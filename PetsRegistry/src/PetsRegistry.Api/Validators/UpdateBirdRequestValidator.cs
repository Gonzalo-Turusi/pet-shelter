using FluentValidation;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Validators;

public class UpdateBirdRequestValidator : AbstractValidator<UpdateBirdRequest>
{
    public UpdateBirdRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Breed).IsInEnum();
        RuleFor(x => x.BirthDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).When(x => x.BirthDate.HasValue);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description != null);
        RuleFor(x => x.CageRequirements).MaximumLength(500).When(x => x.CageRequirements != null);
    }
}
