using System.Collections.Concurrent;
using Orbit.Common.Enums;
using Orbit.Providers.Contracts;

namespace Orbit.Providers.Bayt;

/// <summary>
/// Scrapes public Bayt.com server-rendered search pages for job postings matching profile criteria.
/// </summary>
public class BaytProvider(HttpClient httpClient) : IPostingProvider
{
    internal const string BaseUrl = "https://www.bayt.com";
    private const int MaxDegreeOfParallelism = 3;
    private static readonly TimeSpan RequestDelay = TimeSpan.FromSeconds(1);

    public PostingSource Source => PostingSource.Bayt;

    public async Task<IReadOnlyList<ExternalPosting>> FetchPostingsAsync(
        PostingSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        if (criteria.TargetTitles.Count == 0)
            return [];

        var targets = BuildSearchTargets(criteria.TargetTitles, criteria.TargetLocations);
        var discoveredPostings = await ExecuteParallelSearchesAsync(targets, criteria, cancellationToken);

        return discoveredPostings
            .DistinctBy(p => p.Url, StringComparer.OrdinalIgnoreCase)
            .ToList()
            .AsReadOnly();
    }

    private static List<(string Title, string Location)> BuildSearchTargets(
        IReadOnlyList<string> titles,
        IReadOnlyList<string> locations)
    {
        IReadOnlyList<string> targetLocations = locations.Count > 0 ? locations : [string.Empty];

        return titles
            .SelectMany(title => targetLocations.Select(location => (Title: title, Location: location)))
            .ToList();
    }

    private async Task<List<ExternalPosting>> ExecuteParallelSearchesAsync(
        List<(string Title, string Location)> targets,
        PostingSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var discoveredPostings = new ConcurrentBag<ExternalPosting>();

        await Parallel.ForEachAsync(
            targets,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = MaxDegreeOfParallelism,
                CancellationToken = cancellationToken
            },
            async (target, ct) =>
            {
                try
                {
                    var postings = await FetchPostingsForTargetAsync(target.Title, target.Location, criteria, ct);
                    foreach (var posting in postings)
                        discoveredPostings.Add(posting);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch
                {
                    // Allow remaining title/location searches to finish if one target fails.
                }

                await Task.Delay(RequestDelay, ct);
            });

        return discoveredPostings.ToList();
    }

    private async Task<List<ExternalPosting>> FetchPostingsForTargetAsync(
        string title,
        string location,
        PostingSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        string? searchUrl = BaytSearchParameterMapper.BuildSearchUrl(title, location, criteria);
        if (searchUrl is null)
            return [];

        string? html = await FetchHtmlAsync(searchUrl, cancellationToken);
        if (string.IsNullOrWhiteSpace(html))
            return [];

        return BaytPostingParser.ParseCards(html);
    }

    private async Task<string?> FetchHtmlAsync(string searchUrl, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(searchUrl, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
