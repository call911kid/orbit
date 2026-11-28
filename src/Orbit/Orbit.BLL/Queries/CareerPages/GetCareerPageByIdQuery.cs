using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.BLL.Exceptions;
using Orbit.DAL.Context;
using Orbit.DAL.Models;

namespace Orbit.BLL.Queries.CareerPages;

public record GetCareerPageByIdQuery(Guid Id) : IRequest<CareerPageResponse>;

public class GetCareerPageByIdQueryHandler : IRequestHandler<GetCareerPageByIdQuery, CareerPageResponse>
{
    private readonly OrbitDbContext _context;

    public GetCareerPageByIdQueryHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task<CareerPageResponse> Handle(GetCareerPageByIdQuery request, CancellationToken cancellationToken)
    {
        var careerPage = await _context.CareerPages
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CareerPageResponse(
                c.Id,
                c.CompanyName,
                c.Url,
                c.LastVisitedAt,
                c.Notes,
                c.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (careerPage is null)
        {
            throw new EntityNotFoundException(nameof(CareerPage), request.Id);
        }

        return careerPage;
    }
}

public class GetCareerPageByIdQueryValidator : AbstractValidator<GetCareerPageByIdQuery>
{
    public GetCareerPageByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
