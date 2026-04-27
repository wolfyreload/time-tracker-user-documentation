using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TaskTracker.Business.ExceptionModels;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.HourglassIntegration;
using TaskTracker.Business.Models;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class HourglassIntegrationService
{
    private readonly TrackerDBContext _dbContext;
    private readonly TimeSummaryService _timeSummaryService;

    public HourglassIntegrationService(
        TrackerDBContext dbContext,
        TimeSummaryService timeSummaryService
    )
    {
        _dbContext = dbContext;
        _timeSummaryService = timeSummaryService;
    }

    public HourglassIntegrationEditModel GetHourglassIntegrationSettings()
    {
        var enableIntegration = RetentionConfig.GetSettingString(
            "HourglassEnableIntegration",
            "false"
        );
        var hourglassUrl = RetentionConfig.GetSettingString("HourglassUrl", "");
        var encryptedApiKey = RetentionConfig.GetSettingString("HourglassApiKey", "");

        return new HourglassIntegrationEditModel
        {
            EnableIntegration = enableIntegration.Equals(
                "true",
                StringComparison.OrdinalIgnoreCase
            ),
            HourglassUrl = hourglassUrl,
            HourglassApiKey = EncryptionHelper.Decrypt(encryptedApiKey),
        };
    }

    public void UpdateHourglassIntegrationSettings(HourglassIntegrationEditModel model)
    {
        var encryptedApiKey = EncryptionHelper.Encrypt(model.HourglassApiKey);

        RetentionConfig.SaveSettingString(
            _dbContext,
            "HourglassEnableIntegration",
            model.EnableIntegration.ToString().ToLower()
        );
        RetentionConfig.SaveSettingString(_dbContext, "HourglassUrl", model.HourglassUrl);
        RetentionConfig.SaveSettingString(_dbContext, "HourglassApiKey", encryptedApiKey);
    }

    public async Task<HourglassApiTestResult> TestHourglassApiKey(string url, string apiKey)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(apiKey))
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = "URL and API Key are required",
                };
            }

            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            var requestBody = new { ApiKey = apiKey };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var testUrl = url.TrimEnd('/') + "/api/Auth/LoginWithApiKey";
            var response = await client.PostAsync(testUrl, content);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = "Invalid API Key",
                };
            }

            if (!response.IsSuccessStatusCode)
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = "Invalid response from Hourglass API",
                };
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = "Invalid response from Hourglass API",
                };
            }

            return new HourglassApiTestResult
            {
                IsSuccess = true,
                Message = "API Key is valid and connection successful",
            };
        }
        catch (HttpRequestException ex)
        {
            return new HourglassApiTestResult
            {
                IsSuccess = false,
                Message = $"Connection error: {ex.Message}",
            };
        }
        catch (TaskCanceledException)
        {
            return new HourglassApiTestResult { IsSuccess = false, Message = "Request timed out" };
        }
        catch (Exception ex)
        {
            return new HourglassApiTestResult
            {
                IsSuccess = false,
                Message = $"Unexpected error: {ex.Message}",
            };
        }
    }

    public async Task<HourglassImportResult> ImportHourglassProjectData()
    {
        try
        {
            var settings = GetHourglassIntegrationSettings();

            if (
                !settings.EnableIntegration
                || string.IsNullOrWhiteSpace(settings.HourglassUrl)
                || string.IsNullOrWhiteSpace(settings.HourglassApiKey)
            )
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = "Hourglass integration is not properly configured",
                };
            }

            // First authenticate to get JWT token
            using var client = GetHttpClient();

            var jwtToken = await GetJwtToken(settings, client);

            var projectData = await GetHourglassProjectData(client, jwtToken, settings);

            var importedCount = await ImportHourglassProjectsInternal(projectData);

            return new HourglassImportResult
            {
                IsSuccess = true,
                Message = $"Successfully imported {importedCount} project combinations",
                ImportedCount = importedCount,
            };
        }
        catch (HourglassApiException hae)
        {
            return new HourglassImportResult { IsSuccess = false, Message = hae.Message };
        }
        catch (HttpRequestException ex)
        {
            return new HourglassImportResult
            {
                IsSuccess = false,
                Message = $"Connection error: {ex.Message}",
            };
        }
        catch (TaskCanceledException)
        {
            return new HourglassImportResult { IsSuccess = false, Message = "Request timed out" };
        }
        catch (Exception ex)
        {
            return new HourglassImportResult
            {
                IsSuccess = false,
                Message = $"Unexpected error: {ex.Message}",
            };
        }
    }

    private static HttpClient GetHttpClient()
    {
        HttpClient? client = null;
        try
        {
            client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(60);
            return client;
        }
        catch
        {
            client?.Dispose();
            throw;
        }
    }

    private static async Task<string> GetJwtToken(
        HourglassIntegrationEditModel settings,
        HttpClient client
    )
    {
        var authRequestBody = new { ApiKey = settings.HourglassApiKey };
        var authJson = JsonSerializer.Serialize(authRequestBody);
        var authContent = new StringContent(authJson, Encoding.UTF8, "application/json");

        var authUrl = settings.HourglassUrl.TrimEnd('/') + "/api/Auth/LoginWithApiKey";
        var authResponse = await client.PostAsync(authUrl, authContent);

        if (!authResponse.IsSuccessStatusCode)
        {
            throw new HourglassApiException("Failed to authenticate with Hourglass API");
        }

        var jwtToken = await authResponse.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(jwtToken))
        {
            throw new HourglassApiException("Blank token returned from Hourglass API");
        }

        return jwtToken;
    }

    private static async Task<HourglassProjectDataModel[]> GetHourglassProjectData(
        HttpClient client,
        string jwtToken,
        HourglassIntegrationEditModel settings
    )
    {
        // Set authorization header for subsequent requests
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken.Trim('"'));

        // Get project data from Hourglass
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var dataUrl =
            settings.HourglassUrl.TrimEnd('/')
            + $"/api/TimeCapture/GetEmployeeProjectInformation?date={today}";
        var dataResponse = await client.GetAsync(dataUrl);

        if (!dataResponse.IsSuccessStatusCode)
        {
            throw new HourglassApiException(
                $"Failed to retrieve project data from Hourglass API: {dataResponse.StatusCode}"
            );
        }

        var jsonData = await dataResponse.Content.ReadAsStringAsync();
        var projectData = JsonSerializer.Deserialize<HourglassProjectDataModel[]>(
            jsonData,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (projectData == null || projectData.Length == 0)
        {
            throw new HourglassApiException($"No project data found to import");
        }

        return projectData;
    }

    private async Task<int> ImportHourglassProjectsInternal(HourglassProjectDataModel[] projectData)
    {
        // Import unique combinations of Client/Project/Activity
        var uniqueCombinations = projectData
            .GroupBy(p => new
            {
                p.ClientName,
                p.ProjectName,
                p.ActivityName,
            })
            .Select(g => g.First())
            .ToList();

        int importedCount = 0;
        foreach (var item in uniqueCombinations)
        {
            if (
                string.IsNullOrWhiteSpace(item.ClientName)
                || string.IsNullOrWhiteSpace(item.ProjectName)
                || string.IsNullOrWhiteSpace(item.ActivityName)
            )
            {
                continue;
            }

            // Use existing helper methods to create/get entities
            var dbClient = CaptureHelper.GetDBClient(_dbContext, item.ClientName);
            var dbProject = CaptureHelper.GetDBProject(_dbContext, dbClient, item.ProjectName);
            var dbActivity = CaptureHelper.GetDBActivity(
                _dbContext,
                dbClient,
                dbProject,
                item.ActivityName
            );

            importedCount++;
        }

        await _dbContext.SaveChangesAsync();
        return importedCount;
    }

    public string CaptureHourglassTimeForDay(DateTime date)
    {
        using var client = GetHttpClient();
        var settings = GetHourglassIntegrationSettings();
        var jwtToken = GetJwtToken(settings, client).Result;

        var projectData = GetHourglassProjectData(client, jwtToken, settings).Result;
        var currentHourglassEntries = GetHourglassTimeEntries(client, jwtToken, settings, date);
        var timeTrackerEntries = GetTimeTrackerEntries(projectData, currentHourglassEntries, date);

        CallHourglassBulkCaptureTime(client, jwtToken, date, settings, timeTrackerEntries);
        return @$"Ignored {timeTrackerEntries.CountNotFoundInHourglass} entries, already captured {timeTrackerEntries.CountAlreadyInHourglass} entries, added/updated {timeTrackerEntries.CountInsertedInHourglass} entries";
    }

    private HourglassBulkTimeCaptureModel[] GetHourglassTimeEntries(
        HttpClient client,
        string jwtToken,
        HourglassIntegrationEditModel settings,
        DateTime date
    )
    {
        // Set authorization header for subsequent requests
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken.Trim('"'));

        // Get project data from Hourglass
        var stringDate = date.ToString("yyyy-MM-dd");
        var dataUrl =
            settings.HourglassUrl.TrimEnd('/')
            + $"/api/BulkTimeCapture/BulkExportTime?date={stringDate}";
        var dataResponse = client.GetAsync(dataUrl).Result;

        if (!dataResponse.IsSuccessStatusCode)
        {
            throw new HourglassApiException(
                $"Failed to retrieve BulkTimeCapture/BulkExportTime from Hourglass API: {dataResponse.StatusCode}"
            );
        }

        var jsonData = dataResponse.Content.ReadAsStringAsync().Result;
        var hourglassTimeData =
            JsonSerializer.Deserialize<HourglassBulkTimeCaptureModel[]>(
                jsonData,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? [];

        foreach (var item in hourglassTimeData)
        {
            item.ClientName = item.ClientName.Trim();
            item.ProjectName = item.ProjectName.Trim();
            item.ActivityName = item.ActivityName.Trim();
            item.ExternalReferenceCode = item.ExternalReferenceCode.Trim();
            item.Comment = item.Comment.Trim();
        }

        return hourglassTimeData;
    }

    private TrimeTrackerEntryModel GetTimeTrackerEntries(
        HourglassProjectDataModel[] projectData,
        HourglassBulkTimeCaptureModel[] currentHourglassEntries,
        DateTime date
    )
    {
        var countNotFoundInHourglass = 0;
        var countAlreadyInHourglass = 0;
        var countUpdatedInHourglass = 0;
        var timeSummary = _timeSummaryService.GetTimeSummaryForDay(date);
        // Format the results in the way that hourglass requires it
        var newHourglassEntries = timeSummary
            .ItemList.Select(t => new HourglassBulkTimeCaptureModel()
            {
                EntryID = 0,
                ClientName = t.ClientName.Trim(),
                ProjectName = t.ProjectName.Trim(),
                AllocationName = "",
                ActivityName = t.ActivityName.Trim(),
                Billable = "Y",
                ExternalReferenceCode = t.TicketNumber.Trim(),
                Comment = t.TaskDescription.Trim(),
                IsAfterHours = false,
                Minutes = t.TimeTakenInMinutesRounded,
            })
            .ToList();

        var resultsToRemove = new List<HourglassBulkTimeCaptureModel>();
        foreach (var row in newHourglassEntries)
        {
            var matchingHourglassProjectData = projectData.FirstOrDefault(p =>
                p.ClientName.Trim() == row.ClientName.Trim()
                && p.ProjectName.Trim() == row.ProjectName.Trim()
                && p.ActivityName.Trim() == row.ActivityName.Trim()
            );

            if (matchingHourglassProjectData == null)
            {
                countNotFoundInHourglass++;
                resultsToRemove.Add(row);
                continue;
            }

            var currentHourglassEntry = currentHourglassEntries.FirstOrDefault(p =>
                p.ClientName.Trim() == row.ClientName.Trim()
                && p.ProjectName.Trim() == row.ProjectName.Trim()
                && p.ActivityName.Trim() == row.ActivityName.Trim()
                && p.Comment.Trim() == row.Comment.Trim()
                && p.ExternalReferenceCode.Trim() == row.ExternalReferenceCode.Trim()
            );

            if (currentHourglassEntry != null)
            {
                row.EntryID = currentHourglassEntry.EntryID;
            }

            row.AllocationName = matchingHourglassProjectData.AllocationName;
            row.Minutes = CalculateTaskMinutes(
                row.Minutes,
                matchingHourglassProjectData,
                currentHourglassEntry
            );
            if (!matchingHourglassProjectData.IsBillable)
                row.Billable = "N";

            // Remove entries where all fields match currentHourglassEntries
            if (currentHourglassEntries.Any(c => Equals(c, row)))
                resultsToRemove.Add(row);
        }

        // Remove entries we don't want to send to hourglass
        foreach (var row in resultsToRemove)
        {
            countAlreadyInHourglass++;
            newHourglassEntries.Remove(row);
        }

        countUpdatedInHourglass = newHourglassEntries.Count;

        var model = new TrimeTrackerEntryModel()
        {
            ModelList = newHourglassEntries.ToArray(),
            CountNotFoundInHourglass = countNotFoundInHourglass,
            CountAlreadyInHourglass = countAlreadyInHourglass,
            CountInsertedInHourglass = countUpdatedInHourglass,
        };

        return model;
    }

    private static int CalculateTaskMinutes(
        int timeTrackerRowMinutes,
        HourglassProjectDataModel matchingHourglassProjectData,
        HourglassBulkTimeCaptureModel? currentHourglassEntry
    )
    {
        if (currentHourglassEntry != null && timeTrackerRowMinutes < currentHourglassEntry.Minutes)
        {
            // If there is a current entry that is higher than what we have here, use that value
            timeTrackerRowMinutes = currentHourglassEntry.Minutes;
        }
        else
        {
            // Round up to the nearest increment
            if (matchingHourglassProjectData.MinimumTime > timeTrackerRowMinutes)
                timeTrackerRowMinutes = matchingHourglassProjectData.MinimumTime;
            timeTrackerRowMinutes =
                timeTrackerRowMinutes
                / matchingHourglassProjectData.MinimumTimeIncrement
                * matchingHourglassProjectData.MinimumTimeIncrement;
        }
        return timeTrackerRowMinutes;
    }

    private void CallHourglassBulkCaptureTime(
        HttpClient client,
        string jwtToken,
        DateTime date,
        HourglassIntegrationEditModel settings,
        TrimeTrackerEntryModel entryModel
    )
    {
        var timeTrackerEntries = entryModel.ModelList;
        if (timeTrackerEntries.Length == 0)
            return;

        var stringDate = date.ToString("yyyy-MM-dd");
        // Set authorization header for subsequent requests
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            jwtToken.Trim('"')
        );

        // Get project data from Hourglass
        var dataUrl =
            settings.HourglassUrl.TrimEnd('/')
            + $"/api/BulkTimeCapture/BulkImportTime?date={stringDate}";
        var messageJson = JsonSerializer.Serialize(timeTrackerEntries);
        var buffer = Encoding.UTF8.GetBytes(messageJson);
        var byteContent = new ByteArrayContent(buffer);
        byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        var dataResponse = client.PostAsync(dataUrl, byteContent).Result;

        if (!dataResponse.IsSuccessStatusCode)
        {
            var apiErrorMessage = dataResponse.Content.ReadAsStringAsync().Result;
            throw new HourglassApiException(
                $"Failed to capture time on Hourglass API: {apiErrorMessage}"
            );
        }
    }
}
