using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.Common.Pagination;
using Orbit.DAL.Context;

namespace Orbit.BLL.Queries.CareerPages;

public record GetCareerPagesQuery(
    PagingQuery Paging,
    string? Search = null,
    bool? UnvisitedOnly = null
) : IRequest<PagedResponse<CareerPageResponse>>;

public class GetCareerPagesQueryHandler : IRequestHandler<GetCareerPagesQuery, PagedResponse<CareerPageResponse>>
{
    private readonly OrbitDbContext _context;

    public GetCareerPagesQueryHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<CareerPageResponse>> Handle(GetCareerPagesQuery request, CancellationToken cancellationToken)
    {
        var page = request.Paging.Page;
        var pageSize = request.Paging.PageSize;

        var query = _context.CareerPages.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(c =>
                EF.Functions.Like(c.CompanyName, $"%{term}%") ||
                EF.Functions.Like(c.Url, $"%{term}%"));
        }

        if (request.UnvisitedOnly.HasValue)
        {
            query = request.UnvisitedOnly.Value
                ? query.Where(c => c.LastVisitedAt == null)
                : query.Where(c => c.LastVisitedAt != null);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.LastVisitedAt)
            .ThenBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CareerPageResponse(
                c.Id,
                c.CompanyName,
                c.Url,
                c.LastVisitedAt,
                c.Notes,
                c.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResponse<CareerPageResponse>(items, page, pageSize, totalCount);
    }
}

public class GetCareerPagesQueryValidator : AbstractValidator<GetCareerPagesQuery>
{
    public GetCareerPagesQueryValidator()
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
