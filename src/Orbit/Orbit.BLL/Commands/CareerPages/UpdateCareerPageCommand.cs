using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.BLL.Exceptions;
using Orbit.DAL.Context;
using Orbit.DAL.Models;

namespace Orbit.BLL.Commands.CareerPages;

public record UpdateCareerPageCommand(
    Guid Id,
    string CompanyName,
    string Url,
    string? Notes = null
) : IRequest;

public class UpdateCareerPageCommandHandler : IRequestHandler<UpdateCareerPageCommand>
{
    private readonly OrbitDbContext _context;

    public UpdateCareerPageCommandHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCareerPageCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.CareerPages
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException(nameof(CareerPage), request.Id);
        }

        var url = request.Url.Trim();
        var urlInUse = await _context.CareerPages
            .IgnoreQueryFilters()
            .AnyAsync(c => c.Id != request.Id && c.Url == url, cancellationToken);

        if (urlInUse)
        {
            throw new ValidationException(
            [
                new ValidationFailure(nameof(request.Url), "A career page with this URL already exists.")
            ]);
        }

        entity.CompanyName = request.CompanyName.Trim();
        entity.Url = url;
        entity.Notes = CareerPageValidation.NormalizeOptionalNotes(request.Notes);

        await _context.SaveChangesAsync(cancellationToken);
    }
}

public class UpdateCareerPageCommandValidator : AbstractValidator<UpdateCareerPageCommand>
{
    public UpdateCareerPageCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");

        RuleFor(x => x.CompanyName).ValidCompanyName();
        RuleFor(x => x.Url).ValidCareerPageUrl();
        RuleFor(x => x.Notes)
            .ValidNotes()
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
