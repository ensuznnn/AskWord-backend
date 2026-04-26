using FluentValidation;
using AskMeBackend.Application.DTOs.User;

public class UpdateUserProfileDtoValidator
    : AbstractValidator<UpdateUserProfileDto>
{
    public UpdateUserProfileDtoValidator()
    {
        //RuleFor(x => x.FirstName)
        //    .MaximumLength(50)
        //    .Matches(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]*$")
        //    .When(x => x.FirstName != null)
        //    .WithMessage("FirstName contains invalid characters");

        //RuleFor(x => x.LastName)
        //    .MaximumLength(50)
        //    .Matches(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]*$")
        //    .When(x => x.LastName != null)
        //    .WithMessage("LastName contains invalid characters");

        //RuleFor(x => x.DateOfBirth)
        //    .LessThan(DateTime.UtcNow)
        //    .When(x => x.DateOfBirth.HasValue)
        //    .WithMessage("DateOfBirth cannot be in the future");

        //RuleFor(x => x.Gender)
        //    .Must(BeValidGender)
        //    .When(x => x.Gender != null)
        //    .WithMessage("Gender must be male, female or other");

        //RuleFor(x => x.MainLanguage)
        //    .MaximumLength(10)
        //    .Matches(@"^[a-zA-Z\-]*$")
        //    .When(x => x.MainLanguage != null);

        //RuleFor(x => x.TimeZone)
        //    .MaximumLength(50)
        //    .When(x => x.TimeZone != null);

        //RuleFor(x => x.PreferredLanguages)
        //    .Must(list => list!.Count <= 10)
        //    .When(x => x.PreferredLanguages != null)
        //    .WithMessage("You can select max 10 languages");

        //RuleForEach(x => x.PreferredLanguages)
        //    .NotEmpty()
        //    .MaximumLength(10)
        //    .When(x => x.PreferredLanguages != null);
    }

    private bool BeValidGender(string? gender)
    {
        return gender is null ||
               gender == "male" ||
               gender == "female" ||
               gender == "other";
    }
}