using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MediatR;
using ModelContextProtocol.Server;
using Orbit.BLL.Commands.CareerPages;
using Orbit.BLL.Queries.CareerPages;
using Orbit.Common.Pagination;

namespace Orbit.PL.Mcp;

[McpServerToolType]
public sealed class CareerPageMcpTools(ISender sender)
{
    [McpServerTool(Name = "list_career_pages", ReadOnly = true, Idempotent = true)]
    [Description("List career pages ordered by oldest visit first (unvisited first).")]
    public Task<PagedResponse<CareerPageResponse>> ListCareerPagesAsync(
        [Range(1, int.MaxValue)] int page = 1,
        [Range(1, 100)] int pageSize = 20,
        [Description("Matches company name or URL."), MaxLength(200)] string? search = null,
        bool? unvisitedOnly = null,
        CancellationToken cancellationToken = default) =>
        sender.Send(
            new GetCareerPagesQuery(new PagingQuery(page, pageSize), search, unvisitedOnly),
            cancellationToken);

    [McpServerTool(Name = "get_career_page_by_id", ReadOnly = true, Idempotent = true)]
    [Description("Get a career page by ID.")]
    public Task<CareerPageResponse> GetCareerPageByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        sender.Send(new GetCareerPageByIdQuery(id), cancellationToken);

    [McpServerTool(Name = "create_career_page", Destructive = false, Idempotent = true)]
    [Description("Add a career page or restore an existing one matching the URL. Returns its ID.")]
    public Task<Guid> CreateCareerPageAsync(
        [Required, MaxLength(150)] string companyName,
        [Required, MaxLength(850)] string url,
        [MaxLength(1000)] string? notes = null,
        CancellationToken cancellationToken = default) =>
        sender.Send(new CreateCareerPageCommand(companyName, url, notes), cancellationToken);

    [McpServerTool(Name = "record_career_page_visit", Destructive = false, Idempotent = true)]
    [Description("Update LastVisitedAt (defaults to UTC now) and optional notes.")]
    public async Task<string> RecordCareerPageVisitAsync(
        Guid id,
        DateTime? lastVisitedAt = null,
        [MaxLength(1000)] string? notes = null,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(new RecordCareerPageVisitCommand(id, lastVisitedAt, notes), cancellationToken);
        return "Career page visit recorded.";
    }
}
