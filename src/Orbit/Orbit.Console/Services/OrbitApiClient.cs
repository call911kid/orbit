using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orbit.Common.Enums;
using Orbit.Common.Pagination;
using Orbit.Console.Models;

namespace Orbit.Console.Services;

public sealed class OrbitApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public OrbitApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateClient(string baseUrl, string apiKey)
    {
        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            client.DefaultRequestHeaders.Remove("X-Api-Key");
            client.DefaultRequestHeaders.TryAddWithoutValidation("X-Api-Key", apiKey);
        }
        return client;
    }

    public async Task<List<SearchProfileViewModel>> GetProfilesAsync(string baseUrl, string apiKey)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.GetFromJsonAsync<ApiEnvelope<List<SearchProfileApiDto>>>("api/SearchProfiles", JsonOptions);
        
        if (response?.Data == null) return [];

        return response.Data.Select(dto => new SearchProfileViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            IsActive = dto.IsActive,
            TargetJobTitles = dto.TargetJobTitles ?? [],
            TargetLocations = dto.TargetLocations ?? [],
            MaxPostingAgeMinutes = dto.MaxPostingAgeMinutes,
            Workplace = dto.Workplace,
            Experience = dto.Experience,
            JobType = dto.JobType,
            TelegramChatId = dto.TelegramChatId ?? string.Empty,
            BotToken = dto.BotToken ?? string.Empty,
            Schedules = (dto.Schedules ?? []).Select(s => new ProviderScheduleModel
            {
                Source = s.Source,
                Name = s.Source switch
                {
                    PostingSource.LinkedIn => "LinkedIn Jobs",
                    PostingSource.Bayt => "Bayt Jobs",
                    PostingSource.CustomCareerPage => "Custom Career Pages",
                    _ => s.Source.ToString()
                },
                Subtitle = s.Source switch
                {
                    PostingSource.LinkedIn => "Guest HTTP Ingestion",
                    PostingSource.Bayt => "Public HTML Ingestion",
                    PostingSource.CustomCareerPage => "Direct ATS Crawl",
                    _ => "Job Scraper"
                },
                IntervalMinutes = s.IntervalMinutes,
                IsEnabled = s.IsEnabled
            }).ToList(),
            CreatedAt = dto.CreatedAt
        }).ToList();
    }

    public async Task<Guid> CreateProfileAsync(string baseUrl, string apiKey, SearchProfileViewModel model)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new
        {
            name = model.Name,
            description = model.Description,
            targetJobTitles = model.TargetJobTitles,
            targetLocations = model.TargetLocations,
            maxPostingAgeMinutes = model.MaxPostingAgeMinutes,
            workplace = model.Workplace,
            experience = model.Experience,
            jobType = model.JobType,
            telegramChatId = model.TelegramChatId,
            botToken = model.BotToken
        };

        var response = await client.PostAsJsonAsync("api/SearchProfiles", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<Guid>>(JsonOptions);
        return result?.Data ?? Guid.Empty;
    }

    public async Task UpdateProfileAsync(string baseUrl, string apiKey, SearchProfileViewModel model)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new
        {
            name = model.Name,
            description = model.Description,
            targetJobTitles = model.TargetJobTitles,
            targetLocations = model.TargetLocations,
            maxPostingAgeMinutes = model.MaxPostingAgeMinutes,
            workplace = model.Workplace,
            experience = model.Experience,
            jobType = model.JobType,
            telegramChatId = model.TelegramChatId,
            botToken = model.BotToken
        };

        var response = await client.PutAsJsonAsync($"api/SearchProfiles/{model.Id}", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task SetProfileStatusAsync(string baseUrl, string apiKey, Guid id, bool isActive)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { isActive };
        var response = await client.PutAsJsonAsync($"api/SearchProfiles/{id}/status", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task DeleteProfileAsync(string baseUrl, string apiKey, Guid id)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.DeleteAsync($"api/SearchProfiles/{id}");
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task<List<ExcludedCompanyModel>> GetExcludedCompaniesAsync(string baseUrl, string apiKey)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.GetFromJsonAsync<ApiEnvelope<List<ExcludedCompanyModel>>>("api/excluded-companies", JsonOptions);
        return response?.Data ?? [];
    }

    public async Task<Guid> AddExcludedCompanyAsync(string baseUrl, string apiKey, string name)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { name };
        var response = await client.PostAsJsonAsync("api/excluded-companies", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<Guid>>(JsonOptions);
        return result?.Data ?? Guid.Empty;
    }

    public async Task DeleteExcludedCompanyAsync(string baseUrl, string apiKey, Guid id)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.DeleteAsync($"api/excluded-companies/{id}");
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task ConfigureScheduleAsync(string baseUrl, string apiKey, Guid searchProfileId, PostingSource source, int intervalMinutes)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { intervalMinutes };
        var response = await client.PutAsJsonAsync($"api/search-profiles/{searchProfileId}/schedules/{source}", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task SetScheduleStatusAsync(string baseUrl, string apiKey, Guid searchProfileId, PostingSource source, bool isEnabled)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { isEnabled };
        var response = await client.PutAsJsonAsync($"api/search-profiles/{searchProfileId}/schedules/{source}/status", payload, JsonOptions);
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task RemoveScheduleAsync(string baseUrl, string apiKey, Guid searchProfileId, PostingSource source)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.DeleteAsync($"api/search-profiles/{searchProfileId}/schedules/{source}");
        await EnsureSuccessOrThrowAsync(response);
    }

    public async Task<JobPostingStatsModel> GetJobPostingStatsAsync(string baseUrl, string apiKey)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.GetFromJsonAsync<ApiEnvelope<JobPostingStatsModel>>("api/job-postings/stats", JsonOptions);
        return response?.Data ?? new JobPostingStatsModel(0, 0, 0);
    }

    public async Task<PagedResponse<JobPostingDto>> GetJobPostingsAsync(
        string baseUrl,
        string apiKey,
        int page = 1,
        int pageSize = 20,
        PostingSource? source = null,
        string? search = null,
        bool? isBlocked = null,
        bool? isApplied = null)
    {
        var client = CreateClient(baseUrl, apiKey);
        var query = new List<string>
        {
            $"Page={page}",
            $"PageSize={pageSize}"
        };

        if (source.HasValue) query.Add($"source={source.Value}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        if (isBlocked.HasValue) query.Add($"isBlocked={isBlocked.Value.ToString().ToLowerInvariant()}");
        if (isApplied.HasValue) query.Add($"isApplied={isApplied.Value.ToString().ToLowerInvariant()}");

        var url = $"api/job-postings?{string.Join("&", query)}";
        var response = await client.GetFromJsonAsync<ApiEnvelope<PagedResponse<JobPostingDto>>>(url, JsonOptions);
        return response?.Data ?? new PagedResponse<JobPostingDto>([], page, pageSize, 0);
    }

    public async Task SetJobPostingAppliedAsync(
        string baseUrl,
        string apiKey,
        Guid id,
        bool isApplied,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { isApplied };
        var response = await client.PutAsJsonAsync($"api/job-postings/{id}/applied", payload, JsonOptions, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task<List<ApiKeyItemModel>> GetApiKeysAsync(string baseUrl, string apiKey, CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.GetAsync("api/api-keys", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<List<ApiKeyItemModel>>>(JsonOptions, cancellationToken);
        return result?.Data ?? [];
    }

    public async Task<CreatedApiKeyModel?> CreateApiKeyAsync(
        string baseUrl,
        string apiKey,
        string name,
        Role role,
        int validForMinutes,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { name, role, validForMinutes };
        var response = await client.PostAsJsonAsync("api/api-keys", payload, JsonOptions, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<CreatedApiKeyModel>>(JsonOptions, cancellationToken);
        return result?.Data;
    }

    public async Task RevokeApiKeyAsync(string baseUrl, string apiKey, Guid id, CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.DeleteAsync($"api/api-keys/{id}", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task<CareerPageStatsModel> GetCareerPageStatsAsync(
        string baseUrl,
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.GetAsync("api/career-pages/stats", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<CareerPageStatsModel>>(JsonOptions, cancellationToken);
        return result?.Data ?? new CareerPageStatsModel(0, 0, 0);
    }

    public async Task<PagedResponse<CareerPageDto>> GetCareerPagesAsync(
        string baseUrl,
        string apiKey,
        int page = 1,
        int pageSize = 20,
        string? search = null,
        bool? unvisitedOnly = null,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var query = new List<string>
        {
            $"Page={page}",
            $"PageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        if (unvisitedOnly.HasValue)
        {
            query.Add($"unvisitedOnly={unvisitedOnly.Value.ToString().ToLowerInvariant()}");
        }

        var response = await client.GetAsync($"api/career-pages?{string.Join("&", query)}", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<PagedResponse<CareerPageDto>>>(JsonOptions, cancellationToken);
        return result?.Data ?? new PagedResponse<CareerPageDto>([], page, pageSize, 0);
    }

    public async Task<Guid> CreateCareerPageAsync(
        string baseUrl,
        string apiKey,
        string companyName,
        string url,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { companyName, url, notes };
        var response = await client.PostAsJsonAsync("api/career-pages", payload, JsonOptions, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ApiEnvelope<Guid>>(JsonOptions, cancellationToken);
        return result?.Data ?? Guid.Empty;
    }

    public async Task UpdateCareerPageAsync(
        string baseUrl,
        string apiKey,
        Guid id,
        string companyName,
        string url,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { companyName, url, notes };
        var response = await client.PutAsJsonAsync($"api/career-pages/{id}", payload, JsonOptions, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task RecordCareerPageVisitAsync(
        string baseUrl,
        string apiKey,
        Guid id,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var payload = new { notes };
        var response = await client.PutAsJsonAsync($"api/career-pages/{id}/visit", payload, JsonOptions, cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    public async Task DeleteCareerPageAsync(
        string baseUrl,
        string apiKey,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var client = CreateClient(baseUrl, apiKey);
        var response = await client.DeleteAsync($"api/career-pages/{id}", cancellationToken);
        await EnsureSuccessOrThrowAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessOrThrowAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string? errorMessage = null;
        try
        {
            var errorBody = await response.Content.ReadFromJsonAsync<ApiEnvelope<object>>(JsonOptions, cancellationToken);
            if (errorBody?.Errors is { Count: > 0 })
            {
                errorMessage = string.Join(" ", errorBody.Errors);
            }
            else if (!string.IsNullOrWhiteSpace(errorBody?.Message))
            {
                errorMessage = errorBody.Message;
            }
        }
        catch
        {
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            throw new HttpRequestException(errorMessage, null, response.StatusCode);
        }

        response.EnsureSuccessStatusCode();
    }
}
