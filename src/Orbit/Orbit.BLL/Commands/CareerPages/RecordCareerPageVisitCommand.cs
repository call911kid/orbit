using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.BLL.Exceptions;
using Orbit.DAL.Context;
using Orbit.DAL.Models;

namespace Orbit.BLL.Commands.CareerPages;

public record RecordCareerPageVisitCommand(
    Guid Id,
    DateTime? LastVisitedAt = null,
    string? Notes = null
) : IRequest;

public class RecordCareerPageVisitCommandHandler : IRequestHandler<RecordCareerPageVisitCommand>
{
    private readonly OrbitDbContext _context;

    public RecordCareerPageVisitCommandHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RecordCareerPageVisitCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.CareerPages
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException(nameof(CareerPage), request.Id);
        }

        entity.LastVisitedAt = CareerPageValidation.NormalizeUtc(request.LastVisitedAt) ?? DateTime.UtcNow;

        if (request.Notes is not null)
        {
            entity.Notes = CareerPageValidation.NormalizeOptionalNotes(request.Notes);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}

public class RecordCareerPageVisitCommandValidator : AbstractValidator<RecordCareerPageVisitCommand>
{
    public RecordCareerPageVisitCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");

        RuleFor(x => x.Notes)
            .ValidNotes()
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
