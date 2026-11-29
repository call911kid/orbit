using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MediatR;
using ModelContextProtocol.Server;
using Orbit.BLL.Commands.JobPostings;
using Orbit.BLL.Queries.JobPostings;
using Orbit.Common.Enums;
using Orbit.Common.Pagination;

namespace Orbit.PL.Mcp;

public sealed record JobPostingMatchResult(string Url, bool Exists);

[McpServerToolType]
public sealed class JobPostingMcpTools(ISender sender, IHttpContextAccessor httpContextAccessor)
{
    [McpServerTool(Name = "verify_jobs_exist", ReadOnly = true, Idempotent = true)]
    [Description("Check which job URLs already exist for a source.")]
    public async Task<IReadOnlyList<JobPostingMatchResult>> VerifyJobsExistAsync(
        [MinLength(1), MaxLength(100)] IReadOnlyList<string> urls,
        PostingSource source = PostingSource.CustomCareerPage,
        CancellationToken cancellationToken = default)
    {
        McpInputValidator.ValidateUrls(urls);
        var existing = await sender.Send(new GetMatchingJobPostingsQuery(source, urls), cancellationToken);

        return urls
            .Select(url => new JobPostingMatchResult(url, existing.Contains(url.Trim())))
            .ToList();
    }

    [McpServerTool(Name = "add_job_posting", Destructive = false, Idempotent = true)]
    [Description("Insert discovered job postings; ignores duplicates.")]
    public Task<IReadOnlyList<CreateJobPostingItem>> AddJobPostingAsync(
        [MinLength(1), MaxLength(100)] IReadOnlyList<CreateJobPostingItem> postings,
        CancellationToken cancellationToken = default)
    {
        McpInputValidator.ValidatePostings(postings);
        var discoveredBy = httpContextAccessor.HttpContext?.User?.Identity?.Name;

        return sender.Send(
            new CreateJobPostingsCommand(postings, DiscoveryOrigin.Agent, discoveredBy),
            cancellationToken);
    }

    [McpServerTool(Name = "list_job_postings", ReadOnly = true, Idempotent = true)]
    [Description("List job postings with optional filters.")]
    public Task<PagedResponse<GetJobPostingsResponse>> ListJobPostingsAsync(
        [Range(1, int.MaxValue)] int page = 1,
        [Range(1, 100)] int pageSize = 20,
        PostingSource? source = null,
        [Description("Matches title or company."), MaxLength(200)] string? search = null,
        bool? isBlocked = null,
        bool? isApplied = null,
        CancellationToken cancellationToken = default) =>
        sender.Send(
            new GetJobPostingsQuery(new PagingQuery(page, pageSize), source, search, isBlocked, isApplied),
            cancellationToken);

    //create a new tool to mark job postings as applied
    [McpServerTool(Name = "mark_job_posting_as_applied", Destructive = false, Idempotent = true)]
    [Description("Mark a job posting as applied.")]
    public Task MarkJobPostingAsAppliedAsync(
        [Required]Guid id,
        [Required] bool isApplied,
        CancellationToken cancellationToken = default) =>
        sender.Send(new SetJobPostingAppliedStatusCommand(id, isApplied), cancellationToken);
}
