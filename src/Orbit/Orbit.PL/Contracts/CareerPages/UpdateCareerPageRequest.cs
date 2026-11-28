namespace Orbit.PL.Contracts.CareerPages;

public sealed record UpdateCareerPageRequest(
    string CompanyName,
    string Url,
    string? Notes = null
);
