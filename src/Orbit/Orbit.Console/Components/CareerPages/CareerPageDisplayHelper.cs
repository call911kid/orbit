namespace Orbit.Console.Components.CareerPages;

/// <summary>
/// Shared validation and display formatting helpers for Career Pages UI components.
/// </summary>
internal static class CareerPageDisplayHelper
{
    public const int CompanyNameMaxLength = 200;
    public const int UrlMaxLength = 850;
    public const int NotesMaxLength = 1000;

    public static (bool IsValid, string? ErrorMessage, string TrimmedCompany, string TrimmedUrl, string? NormalizedNotes) ValidateInput(
        string? companyName,
        string? url,
        string? notes)
    {
        var trimmedCompany = (companyName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmedCompany))
        {
            return (false, "Company name is required.", trimmedCompany, string.Empty, null);
        }

        if (trimmedCompany.Length > CompanyNameMaxLength)
        {
            return (false, $"Company name must not exceed {CompanyNameMaxLength} characters.", trimmedCompany, string.Empty, null);
        }

        var trimmedUrl = (url ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(trimmedUrl))
        {
            return (false, "Career page URL is required.", trimmedCompany, trimmedUrl, null);
        }

        if (trimmedUrl.Length > UrlMaxLength)
        {
            return (false, $"URL must not exceed {UrlMaxLength} characters.", trimmedCompany, trimmedUrl, null);
        }

        if (!Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var parsed)
            || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            return (false, "URL must be a valid HTTP or HTTPS address.", trimmedCompany, trimmedUrl, null);
        }

        var normalizedNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (normalizedNotes is not null && normalizedNotes.Length > NotesMaxLength)
        {
            return (false, $"Notes must not exceed {NotesMaxLength} characters.", trimmedCompany, trimmedUrl, normalizedNotes);
        }

        return (true, null, trimmedCompany, trimmedUrl, normalizedNotes);
    }

    public static string FormatLastVisitRelative(DateTime? lastVisitedAtUtc)
    {
        if (!lastVisitedAtUtc.HasValue)
        {
            return "Never";
        }

        var diff = DateTime.UtcNow - DateTime.SpecifyKind(lastVisitedAtUtc.Value, DateTimeKind.Utc);
        if (diff.TotalMinutes < 1)
        {
            return "Just now";
        }

        if (diff.TotalHours < 1)
        {
            return $"{(int)diff.TotalMinutes}m ago";
        }

        if (diff.TotalDays < 1)
        {
            return $"{(int)diff.TotalHours}h ago";
        }

        return $"{(int)diff.TotalDays}d ago";
    }

    public static string FormatExactLocal(DateTime? utcTime, TimeZoneInfo? userTimeZone)
    {
        if (!utcTime.HasValue)
        {
            return "Not visited yet";
        }

        var utc = DateTime.SpecifyKind(utcTime.Value, DateTimeKind.Utc);
        var local = userTimeZone is not null
            ? TimeZoneInfo.ConvertTimeFromUtc(utc, userTimeZone)
            : utc.ToLocalTime();

        return local.ToString("MMM dd, yyyy hh:mm tt");
    }
}
