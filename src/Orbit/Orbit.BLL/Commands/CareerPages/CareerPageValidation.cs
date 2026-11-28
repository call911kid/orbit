using System;
using FluentValidation;

namespace Orbit.BLL.Commands.CareerPages;

internal static class CareerPageValidation
{
    public const int CompanyNameMaxLength = 200;
    public const int UrlMaxLength = 850;
    public const int NotesMaxLength = 1000;

    public static IRuleBuilderOptions<T, string> ValidCompanyName<T>(this IRuleBuilder<T, string> ruleBuilder) =>
        ruleBuilder
            .NotEmpty().WithMessage("CompanyName is required.")
            .MaximumLength(CompanyNameMaxLength)
            .WithMessage($"CompanyName must not exceed {CompanyNameMaxLength} characters.");

    public static IRuleBuilderOptions<T, string> ValidCareerPageUrl<T>(this IRuleBuilder<T, string> ruleBuilder) =>
        ruleBuilder
            .NotEmpty().WithMessage("Url is required.")
            .MaximumLength(UrlMaxLength)
            .WithMessage($"Url must not exceed {UrlMaxLength} characters.")
            .Must(BeValidHttpUrl).WithMessage("Url must be a valid HTTP or HTTPS URL.");

    public static IRuleBuilderOptions<T, string?> ValidNotes<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
        ruleBuilder
            .MaximumLength(NotesMaxLength)
            .WithMessage($"Notes must not exceed {NotesMaxLength} characters.");

    public static bool BeValidHttpUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    public static string? NormalizeOptionalNotes(string? notes) =>
        string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

    public static DateTime? NormalizeUtc(DateTime? timestamp) => timestamp switch
    {
        null => null,
        { Kind: DateTimeKind.Local } local => local.ToUniversalTime(),
        { Kind: DateTimeKind.Unspecified } unspecified => DateTime.SpecifyKind(unspecified, DateTimeKind.Utc),
        var utc => utc
    };
}
