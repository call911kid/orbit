using Microsoft.AspNetCore.Components;

namespace Orbit.Console.Components.Common;

public partial class TruncatedTextPopover : ComponentBase
{
    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public string? Href { get; set; }

    [Parameter]
    public string? Kicker { get; set; }

    [Parameter]
    public bool IsNearBottom { get; set; } = false;

    [Parameter]
    public string TextClass { get; set; } = string.Empty;

    [Parameter]
    public string PopoverTextClass { get; set; } = "font-sans text-slate-800 font-medium";

    [Parameter]
    public string PopoverWidthClass { get; set; } = "w-full min-w-[220px] max-w-sm";

    protected bool HasLink => !string.IsNullOrWhiteSpace(Href);
    protected string PopoverPosition => IsNearBottom ? "bottom-full mb-1.5" : "top-full mt-1.5";
}
