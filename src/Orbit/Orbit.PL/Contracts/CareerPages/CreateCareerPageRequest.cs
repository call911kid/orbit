namespace Orbit.PL.Contracts.CareerPages;

public sealed record CreateCareerPageRequest(
    string CompanyName,
    string Url,
    string? Notes = null
);
