using System;

namespace Orbit.DAL.Models;

/// <summary>
/// Represents a company career page tracked for manual curation and agent discovery visits.
/// </summary>
public class CareerPage : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime? LastVisitedAt { get; set; }
    public string? Notes { get; set; }
}
