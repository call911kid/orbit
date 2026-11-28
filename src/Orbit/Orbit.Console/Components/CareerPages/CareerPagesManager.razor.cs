using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Orbit.Console.Models;
using Orbit.Console.Services;

namespace Orbit.Console.Components.CareerPages;

public partial class CareerPagesManager : ComponentBase, IDisposable
{
    [Inject] private ConsoleState State { get; set; } = default!;
    [Inject] private OrbitApiClient ApiClient { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;

    private List<CareerPageDto> items = [];
    private bool isLoading = true;
    private string? loadError;
    private int currentPage = 1;
    private const int pageSize = 20;
    private int totalCount;
    private int totalPages = 1;
    private bool hasPreviousPage => currentPage > 1;
    private bool hasNextPage => currentPage < totalPages;

    private bool? unvisitedFilter;
    private string SearchTerm { get; set; } = string.Empty;
    private bool HasActiveFilters => unvisitedFilter.HasValue || !string.IsNullOrWhiteSpace(SearchTerm);

    private bool isCreating;
    private int createResetVersion;
    private Guid? busyStampId;
    private Guid? busyDeleteId;
    private CareerPageDto? editingPage;
    private bool isSavingEdit;

    protected override async Task OnInitializedAsync()
    {
        State.OnChange += HandleStateChanged;
        await LoadDataAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && State.UserTimeZone is null)
        {
            try
            {
                var timeZoneId = await JS.InvokeAsync<string>("eval", "Intl.DateTimeFormat().resolvedOptions().timeZone");
                if (!string.IsNullOrWhiteSpace(timeZoneId))
                {
                    State.UserTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                    StateHasChanged();
                }
            }
            catch
            {
                try
                {
                    var offsetMinutes = await JS.InvokeAsync<int>("eval", "new Date().getTimezoneOffset()");
                    State.UserTimeZone = TimeZoneInfo.CreateCustomTimeZone("BrowserLocal", TimeSpan.FromMinutes(-offsetMinutes), "BrowserLocal", "BrowserLocal");
                    StateHasChanged();
                }
                catch
                {
                }
            }
        }
    }

    private async Task LoadDataAsync()
    {
        isLoading = true;
        loadError = null;
        StateHasChanged();

        try
        {
            var pagedResponse = await ApiClient.GetCareerPagesAsync(
                State.ServerUrl,
                State.SecretKey,
                page: currentPage,
                pageSize: pageSize,
                search: SearchTerm,
                unvisitedOnly: unvisitedFilter);

            items = [.. pagedResponse.Items];
            totalCount = pagedResponse.TotalCount;
            totalPages = pagedResponse.TotalPages;

            await State.RefreshCareerPageStatsAsync();
        }
        catch (Exception ex)
        {
            loadError = $"Failed to load career pages: {ex.Message}";
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private async Task SetVisitFilterAsync(bool? filter)
    {
        if (unvisitedFilter == filter) return;
        unvisitedFilter = filter;
        currentPage = 1;
        await LoadDataAsync();
    }

    private async Task HandleSearchClickAsync()
    {
        currentPage = 1;
        await LoadDataAsync();
    }

    private async Task HandleSearchKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            currentPage = 1;
            await LoadDataAsync();
        }
    }

    private async Task HandleCreateAsync(CareerPageCreateSubmit submit)
    {
        if (isCreating) return;
        isCreating = true;

        try
        {
            await ApiClient.CreateCareerPageAsync(
                State.ServerUrl,
                State.SecretKey,
                submit.CompanyName,
                submit.Url,
                submit.Notes);

            createResetVersion++;
            currentPage = 1;
            State.ShowToast($"Added '{submit.CompanyName}'.");
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            State.ShowToast($"Failed to add career page: {ex.Message}");
        }
        finally
        {
            isCreating = false;
        }
    }

    private async Task HandleStampVisitAsync(Guid id)
    {
        if (busyStampId == id) return;
        busyStampId = id;

        try
        {
            await ApiClient.RecordCareerPageVisitAsync(State.ServerUrl, State.SecretKey, id);
            State.ShowToast("Visit timestamp updated.");
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            State.ShowToast($"Failed to stamp visit: {ex.Message}");
        }
        finally
        {
            busyStampId = null;
        }
    }

    private void HandleOpenEdit(CareerPageDto page) => editingPage = page;

    private void HandleCloseEdit() => editingPage = null;

    private async Task HandleSaveEditAsync(CareerPageEditSubmit submit)
    {
        if (isSavingEdit) return;
        isSavingEdit = true;

        try
        {
            await ApiClient.UpdateCareerPageAsync(
                State.ServerUrl,
                State.SecretKey,
                submit.Id,
                submit.CompanyName,
                submit.Url,
                submit.Notes);

            editingPage = null;
            State.ShowToast($"Updated '{submit.CompanyName}'.");
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            State.ShowToast($"Failed to update career page: {ex.Message}");
        }
        finally
        {
            isSavingEdit = false;
        }
    }

    private async Task HandleDeleteAsync(Guid id)
    {
        if (busyDeleteId == id) return;
        busyDeleteId = id;

        try
        {
            await ApiClient.DeleteCareerPageAsync(State.ServerUrl, State.SecretKey, id);
            if (items.Count == 1 && currentPage > 1)
            {
                currentPage--;
            }

            State.ShowToast("Career page deleted.");
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            State.ShowToast($"Failed to delete career page: {ex.Message}");
        }
        finally
        {
            busyDeleteId = null;
        }
    }

    private async Task GoToPreviousPageAsync()
    {
        if (hasPreviousPage && !isLoading)
        {
            currentPage--;
            await LoadDataAsync();
        }
    }

    private async Task GoToNextPageAsync()
    {
        if (hasNextPage && !isLoading)
        {
            currentPage++;
            await LoadDataAsync();
        }
    }

    private void HandleStateChanged() => InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        State.OnChange -= HandleStateChanged;
    }
}
