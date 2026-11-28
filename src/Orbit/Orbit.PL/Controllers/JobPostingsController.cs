using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Orbit.BLL.Commands.JobPostings;
using Orbit.BLL.Queries.JobPostings;
using Orbit.Common.Enums;
using Orbit.Common.Pagination;
using Orbit.PL.Contracts.JobPostings;
using Orbit.PL.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Orbit.PL.Controllers;

[Authorize]
[ApiController]
[Route("api/job-postings")]
public class JobPostingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public JobPostingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PagingQuery paging,
        [FromQuery] PostingSource? source,
        [FromQuery] string? search,
        [FromQuery] bool? isBlocked,
        [FromQuery] bool? isApplied,
        CancellationToken cancellationToken)
    {
        var query = new GetJobPostingsQuery(paging, source, search, isBlocked, isApplied);
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse.Success(result));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    [HttpPut("{id:guid}/applied")]
    public async Task<IActionResult> SetApplied(
        Guid id,
        [FromBody] SetJobPostingAppliedRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new SetJobPostingAppliedStatusCommand(id, request.IsApplied), cancellationToken);
        return Ok(ApiResponse.Success());
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        var stats = await _mediator.Send(new GetJobPostingStatsQuery(), cancellationToken);
        return Ok(ApiResponse.Success(stats));
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Agent}")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] IReadOnlyList<CreateJobPostingItem> postings,
        CancellationToken cancellationToken)
    {
        var origin = User.IsInRole(Roles.Agent) ? DiscoveryOrigin.Agent : DiscoveryOrigin.System;
        var discoveredBy = User.Identity?.Name ?? "System";

        var command = new CreateJobPostingsCommand(postings, origin, discoveredBy);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.Success(result));
    }
}
