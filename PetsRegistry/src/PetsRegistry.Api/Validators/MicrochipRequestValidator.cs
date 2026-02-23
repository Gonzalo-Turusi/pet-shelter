using FluentValidation;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Validators;

public class MicrochipRequestValidator : AbstractValidator<MicrochipRequest>
{
    public MicrochipRequestValidator()
    {
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Id).NotEmpty().MaximumLength(50);
        RuleFor(x => x.InstalledAt).LessThanOrEqualTo(DateTime.UtcNow);
    }
}
