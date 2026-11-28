using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Orbit.Console.Models;

namespace Orbit.Console.Components.CareerPages;

public sealed record CareerPageEditSubmit(Guid Id, string CompanyName, string Url, string? Notes);

public partial class CareerPageEditDialog : ComponentBase
{
    [Parameter] public CareerPageDto? Page { get; set; }
    [Parameter] public bool IsSaving { get; set; }
    [Parameter] public EventCallback<CareerPageEditSubmit> OnSave { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private CareerPageDto? loadedPage;
    private string companyName = string.Empty;
    private string url = string.Empty;
    private string notes = string.Empty;
    private string? validationError;

    protected override void OnParametersSet()
    {
        if (Page is null)
        {
            loadedPage = null;
            validationError = null;
            return;
        }

        if (!ReferenceEquals(Page, loadedPage))
        {
            loadedPage = Page;
            companyName = Page.CompanyName;
            url = Page.Url;
            notes = Page.Notes ?? string.Empty;
            validationError = null;
        }
    }

    private async Task HandleSubmitAsync()
    {
        if (Page is null || IsSaving) return;

        var (isValid, error, trimmedCompany, trimmedUrl, normalizedNotes) =
            CareerPageDisplayHelper.ValidateInput(companyName, url, notes);

        if (!isValid)
        {
            validationError = error;
            return;
        }

        validationError = null;
        await OnSave.InvokeAsync(new CareerPageEditSubmit(Page.Id, trimmedCompany, trimmedUrl, normalizedNotes));
    }

    private Task HandleCancelAsync() => IsSaving ? Task.CompletedTask : OnCancel.InvokeAsync();

    private Task HandleBackdropClickAsync() => HandleCancelAsync();

    private Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape")
        {
            return HandleCancelAsync();
        }

        return Task.CompletedTask;
    }
}
