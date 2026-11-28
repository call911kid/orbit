using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.DAL.Context;
using Orbit.DAL.Models;

namespace Orbit.BLL.Commands.CareerPages;

public record CreateCareerPageCommand(
    string CompanyName,
    string Url,
    string? Notes = null
) : IRequest<Guid>;

public class CreateCareerPageCommandHandler : IRequestHandler<CreateCareerPageCommand, Guid>
{
    private readonly OrbitDbContext _context;

    public CreateCareerPageCommandHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateCareerPageCommand request, CancellationToken cancellationToken)
    {
        var companyName = request.CompanyName.Trim();
        var url = request.Url.Trim();
        var notes = CareerPageValidation.NormalizeOptionalNotes(request.Notes);

        var existing = await _context.CareerPages
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Url == url, cancellationToken);

        if (existing is not null)
        {
            if (existing.IsDeleted)
            {
                existing.IsDeleted = false;
                existing.CompanyName = companyName;
                existing.Notes = notes;
                existing.LastVisitedAt = null;
                await _context.SaveChangesAsync(cancellationToken);
            }

            return existing.Id;
        }

        var entity = new CareerPage
        {
            CompanyName = companyName,
            Url = url,
            Notes = notes
        };

        _context.CareerPages.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}

public class CreateCareerPageCommandValidator : AbstractValidator<CreateCareerPageCommand>
{
    public CreateCareerPageCommandValidator()
    {
        RuleFor(x => x.CompanyName).ValidCompanyName();
        RuleFor(x => x.Url).ValidCareerPageUrl();
        RuleFor(x => x.Notes)
            .ValidNotes()
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
