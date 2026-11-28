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

public record DeleteCareerPageCommand(Guid Id) : IRequest;

public class DeleteCareerPageCommandHandler : IRequestHandler<DeleteCareerPageCommand>
{
    private readonly OrbitDbContext _context;

    public DeleteCareerPageCommandHandler(OrbitDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteCareerPageCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.CareerPages
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException(nameof(CareerPage), request.Id);
        }

        entity.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public class DeleteCareerPageCommandValidator : AbstractValidator<DeleteCareerPageCommand>
{
    public DeleteCareerPageCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
