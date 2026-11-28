using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Orbit.BLL.Commands.CareerPages;
using Orbit.BLL.Queries.CareerPages;
using Orbit.Common.Enums;
using Orbit.Common.Pagination;
using Orbit.PL.Contracts.CareerPages;
using Orbit.PL.Responses;

namespace Orbit.PL.Controllers;

[Authorize]
[ApiController]
[Route("api/career-pages")]
public class CareerPagesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CareerPagesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PagingQuery paging,
        [FromQuery] string? search,
        [FromQuery] bool? unvisitedOnly,
        CancellationToken cancellationToken)
    {
        var query = new GetCareerPagesQuery(paging, search, unvisitedOnly);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse.Success(result));
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        var stats = await _mediator.Send(new GetCareerPageStatsQuery(), cancellationToken);
        return Ok(ApiResponse.Success(stats));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCareerPageByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse.Success(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    public async Task<IActionResult> Create(
        [FromBody] CreateCareerPageRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCareerPageCommand(request.CompanyName, request.Url, request.Notes);
        var id = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, ApiResponse.Success(id));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCareerPageRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCareerPageCommand(id, request.CompanyName, request.Url, request.Notes);
        await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.Success());
    }

    [HttpPut("{id:guid}/visit")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    public async Task<IActionResult> RecordVisit(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RecordCareerPageVisitRequest? request,
        CancellationToken cancellationToken)
    {
        var body = request ?? new RecordCareerPageVisitRequest();
        var command = new RecordCareerPageVisitCommand(id, body.LastVisitedAt, body.Notes);
        await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.Success());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCareerPageCommand(id);
        await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.Success());
    }
}
