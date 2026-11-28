using System;

namespace Orbit.PL.Contracts.CareerPages;

public sealed record RecordCareerPageVisitRequest(
    DateTime? LastVisitedAt = null,
    string? Notes = null
);
