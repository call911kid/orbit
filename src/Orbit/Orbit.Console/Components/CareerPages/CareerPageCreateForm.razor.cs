using Microsoft.AspNetCore.Components;

namespace Orbit.Console.Components.CareerPages;

public sealed record CareerPageCreateSubmit(string CompanyName, string Url, string? Notes);

public partial class CareerPageCreateForm : ComponentBase
{
    [Parameter] public bool IsBusy { get; set; }
    [Parameter] public int ResetVersion { get; set; }
    [Parameter] public EventCallback<CareerPageCreateSubmit> OnCreate { get; set; }

    private string companyName = string.Empty;
    private string url = string.Empty;
    private string notes = string.Empty;
    private string? validationError;
    private int lastResetVersion;

    protected override void OnParametersSet()
    {
        if (ResetVersion != lastResetVersion)
        {
            lastResetVersion = ResetVersion;
            companyName = string.Empty;
            url = string.Empty;
            notes = string.Empty;
            validationError = null;
        }
    }

    private async Task HandleSubmitAsync()
    {
        if (IsBusy) return;

        var (isValid, error, trimmedCompany, trimmedUrl, normalizedNotes) =
            CareerPageDisplayHelper.ValidateInput(companyName, url, notes);

        if (!isValid)
        {
            validationError = error;
            return;
        }

        validationError = null;
        await OnCreate.InvokeAsync(new CareerPageCreateSubmit(trimmedCompany, trimmedUrl, normalizedNotes));
    }
}
