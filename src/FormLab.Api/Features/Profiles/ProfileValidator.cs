using FluentValidation;
using FormLab.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace FormLab.Api.Features.Profiles;

public sealed class ProfileValidator : AbstractValidator<ProfileRequest>
{
    private static readonly DateOnly MinBirthday = new(1900, 1, 1);

    public ProfileValidator(TimeProvider timeProvider, AppDbContext db)
    {
        RuleFor(x => x.Nickname)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(3, 20).WithMessage("The nickname must have 3 to 20 characters.")
            .Matches("^[A-Za-z0-9_]+$")
            .WithMessage("The nickname can contain only letters, digits, and underscore.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(254)
            .Matches(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$")
            .WithMessage("The email is not valid.")
            .MustAsync(async (email, cancellationToken) =>
                   !await db.Profiles.AnyAsync(p => p.Email == email, cancellationToken))
            .WithMessage("The email is already in use.");

        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Matches(@"^(?:\+33[1-9]|0[1-9])[0-9]{8}$")
            .WithMessage("The phone must be 10 digits starting with 0, or +33 and 9 digits.");

        RuleFor(x => x.Birthday)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(birthday => birthday >= MinBirthday)
            .WithMessage("The birthday must be January 1, 1900 or later.")
            .Must(birthday => birthday <= Today(timeProvider))
            .WithMessage("The birthday cannot be in the future.");

        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Matches("^[0-9]{6}$")
            .WithMessage("The code must have exactly 6 digits.");
    }

    private static DateOnly Today(TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
}
