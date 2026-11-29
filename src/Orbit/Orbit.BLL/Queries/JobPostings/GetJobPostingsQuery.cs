using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Orbit.Common.Enums;
using Orbit.Common.Pagination;
using Orbit.DAL.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Orbit.BLL.Queries.JobPostings;

public record GetJobPostingsQuery(
    PagingQuery Paging,
    PostingSource? Source = null,
    string? Search = null,
    bool? IsBlocked = null,
    bool? IsApplied = null
) : IRequest<PagedResponse<GetJobPostingsResponse>>;

public sealed record GetJobPostingsResponse(
    Guid Id,
    string Title,
    string Company,
    string Location,
    string Url,
    DateTime? PostedAt,
    PostingSource Source,
    string? DescriptionSnippet,
    DateTime CreatedAt,
    bool IsCompanyBlocked,
    bool IsApplied,
    DiscoveryOrigin DiscoveryOrigin = DiscoveryOrigin.System,
    string? DiscoveredBy = null
);

public class GetJobPostingsQueryHandler : IRequestHandler<GetJobPostingsQuery, PagedResponse<GetJobPostingsResponse>>
{
    private readonly OrbitDbContext _context;

    public GetJobPostingsQueryHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<GetJobPostingsResponse>> Handle(GetJobPostingsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Paging.Page;
        var pageSize = request.Paging.PageSize;

        var query = _context.JobPostings.AsNoTracking();

        if (request.Source.HasValue)
        {
            query = query.Where(p => p.Source == request.Source.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(p => EF.Functions.Like(p.Title, $"%{term}%") || EF.Functions.Like(p.Company, $"%{term}%"));
        }

        if (request.IsBlocked.HasValue)
        {
            query = request.IsBlocked.Value
                ? query.Where(p => _context.ExcludedCompanies
                    .Any(e => e.NormalizedName == p.Company.Trim().ToLower()))
                : query.Where(p => !_context.ExcludedCompanies
                    .Any(e => e.NormalizedName == p.Company.Trim().ToLower()));
        }

        if (request.IsApplied.HasValue)
        {
            query = query.Where(p => p.IsApplied == request.IsApplied.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new GetJobPostingsResponse(
                p.Id,
                p.Title,
                p.Company,
                p.Location,
                p.Url,
                p.PostedAt,
                p.Source,
                p.DescriptionSnippet,
                p.CreatedAt,
                _context.ExcludedCompanies.Any(e => e.NormalizedName == p.Company.Trim().ToLower()),
                p.IsApplied,
                p.DiscoveryOrigin,
                p.DiscoveredBy
            ))
            .ToListAsync(cancellationToken);

        return new PagedResponse<GetJobPostingsResponse>(items, page, pageSize, totalCount);
    }
}

public class GetJobPostingsQueryValidator : AbstractValidator<GetJobPostingsQuery>
{
    public GetJobPostingsQueryValidator()
    {
        RuleFor(x => x.Paging)
            .NotNull().WithMessage("Paging parameters are required.");

        When(x => x.Paging is not null, () =>
        {
            RuleFor(x => x.Paging.Page)
                .GreaterThan(0).WithMessage("Page must be greater than or equal to 1.");

            RuleFor(x => x.Paging.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");
        });

        When(x => !string.IsNullOrEmpty(x.Search), () =>
        {
            RuleFor(x => x.Search)
                .MaximumLength(200).WithMessage("Search term must not exceed 200 characters.");
        });
    }
}
