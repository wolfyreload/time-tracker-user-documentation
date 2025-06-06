using System.Text;
using System.Text.Json;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.GlobalConfiguration;
using TaskTracker.Business.Models;
using TaskTracker.Database;
using TaskTracker.Database.Model;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Business;

public class GlobalConfigurationService
{
    private readonly TrackerDBContext _dbContext;

    public GlobalConfigurationService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public GlobalConfigurationEditModel GetGlobalConfigurationSettings()
    {
        var model = new GlobalConfigurationEditModel()
        {
            ScreenPollIntervalInMinutes =
                GlobalConfigurationSettings.ScreenPollIntervalInSeconds / 60,
            NoActivityThresholdInMinutes =
                GlobalConfigurationSettings.NoActivityThresholdInSeconds / 60,
            IdleTimeThresholdMinutes = GlobalConfigurationSettings.IdleTimeThresholdSeconds / 60,
            IsAutoStartEnabled = GlobalConfigurationSettings.IsAutoStartEnabled,
            RoundUpMinutes = GlobalConfigurationSettings.RoundUpMinutes,
            RoundByMinutes = GlobalConfigurationSettings.RoundByMinutes,
        };

        return model;
    }

    public void UpdateGlobalConfigurationSettings(GlobalConfigurationEditModel model)
    {
        GlobalConfigurationSettings.ScreenPollIntervalInSeconds =
            model.ScreenPollIntervalInMinutes * 60;
        GlobalConfigurationSettings.NoActivityThresholdInSeconds =
            model.NoActivityThresholdInMinutes * 60;
        GlobalConfigurationSettings.IdleTimeThresholdSeconds = model.IdleTimeThresholdMinutes * 60;
        GlobalConfigurationSettings.IsAutoStartEnabled = model.IsAutoStartEnabled;
        GlobalConfigurationSettings.RoundUpMinutes = model.RoundUpMinutes;
        GlobalConfigurationSettings.RoundByMinutes = model.RoundByMinutes;
        AutoStartHelper.SetAutoStart(model.IsAutoStartEnabled);
        GlobalConfigurationSettings.SaveSettings(_dbContext);
    }

    public RetentionSettingsEditModel GetRetentionSettings()
    {
        return new RetentionSettingsEditModel
        {
            DatabaseRetentionDays = RetentionConfig.DatabaseRetentionDays,
            ScreenshotRetentionDays = RetentionConfig.ScreenshotRetentionDays,
            DeleteScreenshots = RetentionConfig.DeleteScreenshots,
            DeleteTimeEntries = RetentionConfig.DeleteTimeEntries
        };
    }

    public void UpdateRetentionSettings(RetentionSettingsEditModel model)
    {
        RetentionConfig.DatabaseRetentionDays = model.DatabaseRetentionDays;
        RetentionConfig.ScreenshotRetentionDays = model.ScreenshotRetentionDays;
        RetentionConfig.DeleteScreenshots = model.DeleteScreenshots;
        RetentionConfig.DeleteTimeEntries = model.DeleteTimeEntries;
        RetentionConfig.SaveSettings(_dbContext);
    }

    public HourglassIntegrationEditModel GetHourglassIntegrationSettings()
    {
        var enableIntegration = RetentionConfig.GetSettingString("HourglassEnableIntegration", "false");
        var hourglassUrl = RetentionConfig.GetSettingString("HourglassUrl", "");
        var encryptedApiKey = RetentionConfig.GetSettingString("HourglassApiKey", "");

        return new HourglassIntegrationEditModel
        {
            EnableIntegration = enableIntegration.Equals("true", StringComparison.OrdinalIgnoreCase),
            HourglassUrl = hourglassUrl,
            HourglassApiKey = EncryptionHelper.Decrypt(encryptedApiKey)
        };
    }

    public void UpdateHourglassIntegrationSettings(HourglassIntegrationEditModel model)
    {
        var encryptedApiKey = EncryptionHelper.Encrypt(model.HourglassApiKey);

        RetentionConfig.SaveSettingString(_dbContext, "HourglassEnableIntegration", model.EnableIntegration.ToString().ToLower());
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
                    Message = "URL and API Key are required"
                };
            }

            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            var requestBody = new { ApiKey = apiKey };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var testUrl = url.TrimEnd('/') + "/api/Auth/LoginWithApiKey";
            var response = await client.PostAsync(testUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(responseContent))
                {
                    return new HourglassApiTestResult
                    {
                        IsSuccess = true,
                        Message = "API Key is valid and connection successful"
                    };
                }
                else
                {
                    return new HourglassApiTestResult
                    {
                        IsSuccess = false,
                        Message = "Invalid response from Hourglass API"
                    };
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = "Invalid API Key"
                };
            }
            else
            {
                return new HourglassApiTestResult
                {
                    IsSuccess = false,
                    Message = $"Connection failed: {response.StatusCode}"
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new HourglassApiTestResult
            {
                IsSuccess = false,
                Message = $"Connection error: {ex.Message}"
            };
        }
        catch (TaskCanceledException)
        {
            return new HourglassApiTestResult
            {
                IsSuccess = false,
                Message = "Request timed out"
            };
        }
        catch (Exception ex)
        {
            return new HourglassApiTestResult
            {
                IsSuccess = false,
                Message = $"Unexpected error: {ex.Message}"
            };
        }
    }

    public async Task<HourglassImportResult> ImportHourglassProjectData()
    {
        try
        {
            var settings = GetHourglassIntegrationSettings();

            if (!settings.EnableIntegration || string.IsNullOrWhiteSpace(settings.HourglassUrl) || string.IsNullOrWhiteSpace(settings.HourglassApiKey))
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = "Hourglass integration is not properly configured"
                };
            }

            // First authenticate to get JWT token
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(60);

            var authRequestBody = new { ApiKey = settings.HourglassApiKey };
            var authJson = JsonSerializer.Serialize(authRequestBody);
            var authContent = new StringContent(authJson, Encoding.UTF8, "application/json");

            var authUrl = settings.HourglassUrl.TrimEnd('/') + "/api/Auth/LoginWithApiKey";
            var authResponse = await client.PostAsync(authUrl, authContent);

            if (!authResponse.IsSuccessStatusCode)
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = "Failed to authenticate with Hourglass API"
                };
            }

            var jwtToken = await authResponse.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jwtToken))
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = "Invalid authentication response from Hourglass API"
                };
            }

            // Set authorization header for subsequent requests
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken.Trim('"'));

            // Get project data from Hourglass
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var dataUrl = settings.HourglassUrl.TrimEnd('/') + $"/api/TimeCapture/GetEmployeeProjectInformation?date={today}";
            var dataResponse = await client.GetAsync(dataUrl);

            if (!dataResponse.IsSuccessStatusCode)
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = $"Failed to retrieve project data from Hourglass API: {dataResponse.StatusCode}"
                };
            }

            var jsonData = await dataResponse.Content.ReadAsStringAsync();
            var projectData = JsonSerializer.Deserialize<HourglassProjectDataModel[]>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (projectData == null || projectData.Length == 0)
            {
                return new HourglassImportResult
                {
                    IsSuccess = true,
                    Message = "No project data found to import",
                    ImportedCount = 0
                };
            }

            // Import unique combinations of Client/Project/Activity
            var uniqueCombinations = projectData
                .GroupBy(p => new { p.ClientName, p.ProjectName, p.ActivityName })
                .Select(g => g.First())
                .ToList();

            int importedCount = 0;
            foreach (var item in uniqueCombinations)
            {
                if (string.IsNullOrWhiteSpace(item.ClientName) ||
                    string.IsNullOrWhiteSpace(item.ProjectName) ||
                    string.IsNullOrWhiteSpace(item.ActivityName))
                {
                    continue;
                }

                // Use existing helper methods to create/get entities
                var dbClient = CaptureHelper.GetDBClient(_dbContext, item.ClientName);
                var dbProject = CaptureHelper.GetDBProject(_dbContext, dbClient, item.ProjectName);
                var dbActivity = CaptureHelper.GetDBActivity(_dbContext, dbClient, dbProject, item.ActivityName);

                importedCount++;
            }

            await _dbContext.SaveChangesAsync();

            return new HourglassImportResult
            {
                IsSuccess = true,
                Message = $"Successfully imported {importedCount} project combinations",
                ImportedCount = importedCount
            };
        }
        catch (HttpRequestException ex)
        {
            return new HourglassImportResult
            {
                IsSuccess = false,
                Message = $"Connection error: {ex.Message}"
            };
        }
        catch (TaskCanceledException)
        {
            return new HourglassImportResult
            {
                IsSuccess = false,
                Message = "Request timed out"
            };
        }
        catch (Exception ex)
        {
            return new HourglassImportResult
            {
                IsSuccess = false,
                Message = $"Unexpected error: {ex.Message}"
            };
        }
    }
}
