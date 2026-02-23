using FluentValidation;
using PetsRegistry.Application.Dto;

namespace PetsRegistry.Api.Validators;

public class EndSponsorshipRequestValidator : AbstractValidator<EndSponsorshipRequest>
{
    public EndSponsorshipRequestValidator()
    {
        RuleFor(x => x.EndedAt).LessThanOrEqualTo(DateTime.UtcNow).When(x => x.EndedAt.HasValue);
    }
}
