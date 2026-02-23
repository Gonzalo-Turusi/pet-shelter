using FluentValidation.Results;

namespace PetsRegistry.Api;

public static class ValidationResultExtensions
{
    public static IResult ToValidationProblem(this ValidationResult result)
    {
        if (result.IsValid) return Results.Ok();
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        return Results.ValidationProblem(errors);
    }
}
