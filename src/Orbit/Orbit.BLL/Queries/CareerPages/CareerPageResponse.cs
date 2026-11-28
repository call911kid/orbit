using System;

namespace Orbit.BLL.Queries.CareerPages;

public sealed record CareerPageResponse(
    Guid Id,
    string CompanyName,
    string Url,
    DateTime? LastVisitedAt,
    string? Notes,
    DateTime CreatedAt
);
