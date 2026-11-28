using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using Orbit.Common.Enums;
using Orbit.Providers.Contracts;

namespace Orbit.Providers.Bayt;

/// <summary>
/// Parses Bayt.com search result HTML cards into <see cref="ExternalPosting"/> records.
/// </summary>
internal static partial class BaytPostingParser
{
    private const int MaxExternalIdLength = 100;
    private const int MaxTitleLength = 250;
    private const int MaxCompanyLength = 150;
    private const int MaxLocationLength = 250;
    private const int MaxUrlLength = 1000;
    private const int MaxDescriptionLength = 2000;

    public static List<ExternalPosting> ParseCards(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var cards = doc.DocumentNode.SelectNodes("//li[@data-js-job]");
        if (cards is null || cards.Count == 0)
            return [];

        var postings = new List<ExternalPosting>(cards.Count);

        foreach (var card in cards)
        {
            var posting = ParseCard(card);
            if (posting is not null)
                postings.Add(posting);
        }

        return postings;
    }

    private static ExternalPosting? ParseCard(HtmlNode card)
    {
        var externalId = card.GetAttributeValue("data-job-id", string.Empty).Trim();
        var (title, href) = ExtractTitleAndHref(card);
        if (string.IsNullOrEmpty(externalId) || string.IsNullOrEmpty(title) || string.IsNullOrEmpty(href))
            return null;

        var company = CleanText(card.SelectSingleNode(".//div[contains(@class,'job-company-location-wrapper')]//a")?.InnerText);
        if (string.IsNullOrEmpty(company))
            return null;

        var location = ExtractLocation(card);
        var (postedText, postedAt) = ExtractPostedInfo(card);
        var snippet = ExtractDescriptionSnippet(card);
        var url = ResolveAbsoluteUrl(href);

        return new ExternalPosting(
            ExternalId: Truncate(externalId, MaxExternalIdLength),
            Title: Truncate(title, MaxTitleLength),
            Company: Truncate(company, MaxCompanyLength),
            CompanyIdentifier: null,
            Location: Truncate(location, MaxLocationLength),
            Url: Truncate(url, MaxUrlLength),
            PostedText: postedText,
            PostedAt: postedAt,
            Source: PostingSource.Bayt,
            DescriptionSnippet: snippet
        );
    }

    private static (string Title, string Href) ExtractTitleAndHref(HtmlNode card)
    {
        var titleNode = card.SelectSingleNode(".//a[@data-js-aid='jobID']")
                        ?? card.SelectSingleNode(".//h2//a");

        return (
            Title: CleanText(titleNode?.InnerText),
            Href: titleNode?.GetAttributeValue("href", string.Empty) ?? string.Empty
        );
    }

    private static string ExtractLocation(HtmlNode card)
    {
        var locationText = CleanText(card.SelectSingleNode(".//*[contains(@class,'jb-label-location')]")?.InnerText);
        var remoteText = CleanText(card.SelectSingleNode(".//*[contains(@class,'jb-label-remote')]")?.InnerText);

        if (string.IsNullOrEmpty(remoteText) || locationText.Contains(remoteText, StringComparison.OrdinalIgnoreCase))
            return locationText;

        return string.IsNullOrEmpty(locationText) ? remoteText : $"{locationText}, {remoteText}";
    }

    private static (string? PostedText, DateTime? PostedAt) ExtractPostedInfo(HtmlNode card)
    {
        var dateNode = card.SelectSingleNode(".//*[@data-automation-id='job-active-date']")
                       ?? card.SelectSingleNode(".//*[contains(@class,'jb-date')]//span");

        var postedText = CleanText(dateNode?.InnerText);
        var postedAt = ParseUnixTimestamp(dateNode?.GetAttributeValue("data-automation-jobActiveDate", string.Empty));

        return (string.IsNullOrEmpty(postedText) ? null : postedText, postedAt);
    }

    private static string? ExtractDescriptionSnippet(HtmlNode card)
    {
        var descrNode = card.SelectSingleNode(".//*[contains(@class,'jb-descr')]");
        if (descrNode is null)
            return null;

        var rawText = string.Concat(descrNode.ChildNodes.Where(n => n.NodeType == HtmlNodeType.Text).Select(n => n.InnerText));
        var snippet = CleanText(rawText);

        return string.IsNullOrEmpty(snippet) ? null : Truncate(snippet, MaxDescriptionLength);
    }

    private static string ResolveAbsoluteUrl(string href)
    {
        var rawUrl = href.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? href
            : $"{BaytProvider.BaseUrl}{href}";

        return Uri.TryCreate(rawUrl, UriKind.Absolute, out var parsedUri) ? parsedUri.AbsoluteUri : rawUrl;
    }

    private static DateTime? ParseUnixTimestamp(string? unixTimestamp) =>
        long.TryParse(unixTimestamp, out var seconds) && seconds > 0
            ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
            : null;

    private static string CleanText(string? text) =>
        string.IsNullOrWhiteSpace(text)
            ? string.Empty
            : MultiWhitespaceRegex().Replace(WebUtility.HtmlDecode(text), " ").Trim();

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultiWhitespaceRegex();
}
