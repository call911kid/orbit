using Microsoft.AspNetCore.Components;
using Orbit.Console.Models;

namespace Orbit.Console.Components.CareerPages;

public partial class CareerPagesTable : ComponentBase
{
    [EditorRequired]
    [Parameter] public IReadOnlyList<CareerPageDto> Items { get; set; } = [];

    [Parameter] public int StartRowNumber { get; set; } = 1;
    [Parameter] public bool IsLoading { get; set; }
    [Parameter] public string? ErrorMessage { get; set; }
    [Parameter] public bool HasActiveFilters { get; set; }
    [Parameter] public TimeZoneInfo? UserTimeZone { get; set; }
    [Parameter] public Guid? BusyStampId { get; set; }
    [Parameter] public Guid? BusyDeleteId { get; set; }
    [Parameter] public EventCallback OnRetry { get; set; }
    [Parameter] public EventCallback<Guid> OnStampVisit { get; set; }
    [Parameter] public EventCallback<CareerPageDto> OnEdit { get; set; }
    [Parameter] public EventCallback<Guid> OnDelete { get; set; }

    private Guid? pendingDeleteId;

    private void RequestDelete(Guid id) => pendingDeleteId = id;

    private void CancelDelete() => pendingDeleteId = null;

    private async Task ConfirmDeleteAsync(Guid id)
    {
        if (BusyDeleteId == id) return;
        pendingDeleteId = null;
        await OnDelete.InvokeAsync(id);
    }
}
