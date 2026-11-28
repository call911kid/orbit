using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.DAL.Context;

namespace Orbit.BLL.Queries.CareerPages;

public record GetCareerPageStatsQuery : IRequest<CareerPageStatsResponse>;

public sealed record CareerPageStatsResponse(int VisitedTodayCount, int VisitedWeekCount, int TotalCount);

public class GetCareerPageStatsQueryHandler : IRequestHandler<GetCareerPageStatsQuery, CareerPageStatsResponse>
{
    private readonly OrbitDbContext _context;

    public GetCareerPageStatsQueryHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task<CareerPageStatsResponse> Handle(GetCareerPageStatsQuery request, CancellationToken cancellationToken)
    {
        var todayUtc = DateTime.UtcNow.Date;
        var weekStartUtc = todayUtc.AddDays(-(int)todayUtc.DayOfWeek);

        var stats = await _context.CareerPages
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new CareerPageStatsResponse(
                g.Count(c => c.LastVisitedAt != null && c.LastVisitedAt >= todayUtc),
                g.Count(c => c.LastVisitedAt != null && c.LastVisitedAt >= weekStartUtc),
                g.Count()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return stats ?? new CareerPageStatsResponse(0, 0, 0);
    }
}
