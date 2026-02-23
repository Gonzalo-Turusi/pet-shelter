using FluentValidation;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Validators;

public class AddSponsorRequestValidator : AbstractValidator<AddSponsorRequest>
{
    public AddSponsorRequestValidator()
    {
        RuleFor(x => x.SponsorId).NotEmpty();
        RuleFor(x => x.StartedAt).LessThanOrEqualTo(DateTime.UtcNow).When(x => x.StartedAt.HasValue);
    }
}
