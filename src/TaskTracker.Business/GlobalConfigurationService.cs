using System.Text;
using System.Text.Json;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.GlobalConfiguration;
using TaskTracker.Business.Models;
using TaskTracker.Database;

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
}
