using FluentValidation;
using PetsRegistry.Application.Dto;
using PetsRegistry.Domain.Enums;

namespace PetsRegistry.Api.Validators;

public class UpdateDogRequestValidator : AbstractValidator<UpdateDogRequest>
{
    public UpdateDogRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Breed).IsInEnum();
        RuleFor(x => x.BirthDate).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).When(x => x.BirthDate.HasValue);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description != null);
        RuleFor(x => x.TrainingLevel).IsInEnum().When(x => x.TrainingLevel.HasValue);
    }
}
