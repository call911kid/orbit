using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Orbit.BLL.Exceptions;
using Orbit.DAL.Context;
using Orbit.DAL.Models;

namespace Orbit.BLL.Commands.JobPostings;

public sealed record SetJobPostingAppliedStatusCommand(
    Guid Id,
    bool IsApplied
) : IRequest;

public class SetJobPostingAppliedStatusCommandHandler : IRequestHandler<SetJobPostingAppliedStatusCommand>
{
    private readonly OrbitDbContext _context;

    public SetJobPostingAppliedStatusCommandHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task Handle(SetJobPostingAppliedStatusCommand request, CancellationToken cancellationToken)
    {
        var posting = await _context.JobPostings
            .AsTracking()
            .FirstOrDefaultAsync(jp => jp.Id == request.Id, cancellationToken);

        if (posting is null)
        {
            throw new EntityNotFoundException(nameof(JobPosting), request.Id);
        }

        posting.IsApplied = request.IsApplied;
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public class SetJobPostingAppliedStatusCommandValidator : AbstractValidator<SetJobPostingAppliedStatusCommand>
{
    public SetJobPostingAppliedStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
