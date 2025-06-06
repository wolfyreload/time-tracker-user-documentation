using System.Text;
using System.Text.Json;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.HourglassIntegration;
using TaskTracker.Business.Models;
using TaskTracker.Database;
using TaskTracker.Database.Model;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Business;

public class HourglassIntegrationService
{
    private readonly TrackerDBContext _dbContext;

    public HourglassIntegrationService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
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
            using var client = GetHttpClient();

            var (jwtToken, hourglassImportResult) = await GetJwtToken(settings, client);
            if (hourglassImportResult != null)
                return hourglassImportResult;
            
            if (string.IsNullOrWhiteSpace(jwtToken))
            {
                return new HourglassImportResult
                {
                    IsSuccess = false,
                    Message = "Invalid authentication response from Hourglass API"
                };
            }

            var (projectData, importHourglassProjectData1) = await GetHourglassProjectData(client, jwtToken, settings);
            if (importHourglassProjectData1 != null)
                return importHourglassProjectData1;

            if (projectData == null || projectData.Length == 0)
            {
                return new HourglassImportResult
                {
                    IsSuccess = true,
                    Message = "No project data found to import",
                    ImportedCount = 0
                };
            }

            var importedCount = await ImportHourglassProjectsInternal(projectData);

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
    
    private static async Task<(string? jwtToken, HourglassImportResult? hourglassImportResult)> GetJwtToken(HourglassIntegrationEditModel settings, HttpClient client)
    {
        var authRequestBody = new { ApiKey = settings.HourglassApiKey };
        var authJson = JsonSerializer.Serialize(authRequestBody);
        var authContent = new StringContent(authJson, Encoding.UTF8, "application/json");

        var authUrl = settings.HourglassUrl.TrimEnd('/') + "/api/Auth/LoginWithApiKey";
        var authResponse = await client.PostAsync(authUrl, authContent);

        if (!authResponse.IsSuccessStatusCode)
        {
            return (null, new HourglassImportResult
            {
                IsSuccess = false,
                Message = "Failed to authenticate with Hourglass API"
            });
        }

        var jwtToken = await authResponse.Content.ReadAsStringAsync();
        return (jwtToken, null);
    }
    
    private static async Task<(HourglassProjectDataModel[]? projectData, HourglassImportResult? importHourglassProjectData1)> GetHourglassProjectData(HttpClient client, string jwtToken, HourglassIntegrationEditModel settings)
    {
        // Set authorization header for subsequent requests
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken.Trim('"'));

        // Get project data from Hourglass
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var dataUrl = settings.HourglassUrl.TrimEnd('/') + $"/api/TimeCapture/GetEmployeeProjectInformation?date={today}";
        var dataResponse = await client.GetAsync(dataUrl);

        if (!dataResponse.IsSuccessStatusCode)
        {
            return (null, new HourglassImportResult
            {
                IsSuccess = false,
                Message = $"Failed to retrieve project data from Hourglass API: {dataResponse.StatusCode}"
            });
        }

        var jsonData = await dataResponse.Content.ReadAsStringAsync();
        var projectData = JsonSerializer.Deserialize<HourglassProjectDataModel[]>(jsonData, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        return (projectData, null);
    }
    
    private async Task<int> ImportHourglassProjectsInternal(HourglassProjectDataModel[] projectData)
    {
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
        return importedCount;
    }
    
}
