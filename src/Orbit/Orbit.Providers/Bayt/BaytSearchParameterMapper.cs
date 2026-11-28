using System.Text.RegularExpressions;
using Orbit.Common.Enums;
using Orbit.Providers.Contracts;

namespace Orbit.Providers.Bayt;

/// <summary>
/// Maps search criteria into normalized Bayt.com search URLs and query parameters.
/// </summary>
internal static partial class BaytSearchParameterMapper
{
    public static string? BuildSearchUrl(string title, string location, PostingSearchCriteria criteria)
    {
        var titleSlug = SlugifyKeyword(title);
        if (string.IsNullOrEmpty(titleSlug))
            return null;

        var countrySlug = SlugifySegment(location);
        var path = string.IsNullOrEmpty(countrySlug)
            ? $"/en/jobs/{titleSlug}-jobs/"
            : $"/en/{countrySlug}/jobs/{titleSlug}-jobs/";

        var query = new List<string>
        {
            $"filters%5Bjb_last_modification_date_interval%5D%5B%5D={MapAgeInterval(criteria.MaxPostingAge)}",
            "options%5Bsort%5D%5B%5D=d"
        };

        var workplaceFilter = MapWorkplace(criteria.Workplace);
        if (workplaceFilter is not null)
            query.Add(workplaceFilter);

        return $"{BaytProvider.BaseUrl}{path}?{string.Join("&", query)}";
    }

    public static string MapAgeInterval(TimeSpan maxPostingAge) => maxPostingAge switch
    {
        var age when age > TimeSpan.Zero && age <= TimeSpan.FromDays(1) => "3",
        var age when age > TimeSpan.Zero && age <= TimeSpan.FromDays(7) => "2",
        _ => "1"
    };

    public static string? MapWorkplace(WorkplacePreference workplace) =>
        workplace == WorkplacePreference.Remote ? "filters%5Bremote_working_type%5D%5B%5D=1" : null;

    // Mirrors Bayt's JobSearchClassic.js cleanUrlInJobsSearch normalization.
    private static string SlugifyKeyword(string text)
    {
        var cleaned = MultiWhitespaceRegex().Replace(BaytPunctuationRegex().Replace(text, " "), " ").Trim();
        return string.IsNullOrEmpty(cleaned)
            ? string.Empty
            : Uri.EscapeDataString(cleaned).Replace("%20", "-", StringComparison.Ordinal).ToLowerInvariant();
    }

    private static string SlugifySegment(string text) =>
        MultiWhitespaceRegex().Replace(text.Trim().ToLowerInvariant(), "-").Trim('-');

    [GeneratedRegex(@"[~!@$%^*()_={}\[\]\|\\:"";'<>?,\/]+")]
    private static partial Regex BaytPunctuationRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultiWhitespaceRegex();
}
