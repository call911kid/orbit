using System;
using System.Collections.Generic;
using System.Text;
using Orbit.Common.Enums;

namespace Orbit.DAL.Models
{
    public class JobPosting : BaseEntity
    {
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Url { get; set; }
        public DateTime? PostedAt { get; set; }
        public PostingSource Source { get; set; }
        public string? DescriptionSnippet { get; set; }
        public bool IsApplied { get; set; }
        public DiscoveryOrigin DiscoveryOrigin { get; set; } = DiscoveryOrigin.System;
        public string? DiscoveredBy { get; set; }
    }
}
