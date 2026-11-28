using Orbit.BLL.Commands.JobPostings;

namespace Orbit.PL.Mcp;

internal static class McpInputValidator
{
    private const int MaxBatchSize = 100;

    public static void ValidateUrls(IReadOnlyList<string> urls)
    {
        if (urls is not { Count: > 0 })
            throw new ArgumentException("At least one job URL is required.");

        if (urls.Count > MaxBatchSize)
            throw new ArgumentException($"Cannot verify more than {MaxBatchSize} URLs per request.");

        foreach (var url in urls)
            ValidateHttpUrl(url);
    }

    public static void ValidatePostings(IReadOnlyList<CreateJobPostingItem> postings)
    {
        if (postings is not { Count: > 0 })
            throw new ArgumentException("At least one job posting is required.");

        if (postings.Count > MaxBatchSize)
            throw new ArgumentException($"Cannot add more than {MaxBatchSize} postings per request.");

        foreach (var item in postings)
        {
            ValidateRequiredText(item.Title, nameof(item.Title), 250);
            ValidateRequiredText(item.Company, nameof(item.Company), 150);
            ValidateHttpUrl(item.Url);
            ValidateOptionalText(item.Location, nameof(item.Location), 250);
            ValidateOptionalText(item.DescriptionSnippet, nameof(item.DescriptionSnippet), 2000);

            if (!Enum.IsDefined(item.Source))
                throw new ArgumentException("A valid posting source is required.");
        }
    }

    private static void ValidateRequiredText(string? value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{field} is required.");

        if (value.Trim().Length > maxLength)
            throw new ArgumentException($"{field} must not exceed {maxLength} characters.");
    }

    private static void ValidateOptionalText(string? value, string field, int maxLength)
    {
        if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength)
            throw new ArgumentException($"{field} must not exceed {maxLength} characters.");
    }

    private static void ValidateHttpUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Url is required.");

        var trimmed = url.Trim();
        if (trimmed.Length > 1000)
            throw new ArgumentException("Url must not exceed 1000 characters.");

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Url must be a valid absolute HTTP or HTTPS URL.");
        }
    }
}
