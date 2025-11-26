using Dapper;
using Microsoft.Data.Sqlite;
using Serilog;
using TaskTracker.Business;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business.Models;

public static class RetentionConfig
{
    public static int DatabaseRetentionDays { get; set; }
    public static int ScreenshotRetentionDays { get; set; }
    public static bool DeleteScreenshots { get; set; }
    public static bool DeleteTimeEntries { get; set; }

    public static void LoadFromGlobalSettings()
    {
        DatabaseRetentionDays = int.Parse(GetSettingString("DatabaseRetentionDays", "365"));
        ScreenshotRetentionDays = int.Parse(GetSettingString("ScreenshotRetentionDays", "30"));
        DeleteScreenshots = GetSettingString("DeleteScreenshots", "0") == "1";
        DeleteTimeEntries = GetSettingString("DeleteTimeEntries", "0") == "1";
    }

    public static string GetSettingString(string settingName, string defaultValue)
    {
        var connectionString = GlobalConfigurationSettings.ConnectionString;
        using var conn = new SqliteConnection(connectionString);
        try
        {
            var setting = conn.QueryFirstOrDefault<GlobalConfigurationDatabaseModel>(
                "SELECT ConfigurationValue FROM GlobalConfiguration WHERE ConfigurationName = @Name",
                new { Name = settingName }
            );
            return setting?.ConfigurationValue ?? defaultValue;
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Failed to read setting '{settingName}' from database");
            return defaultValue;
        }
    }

    public static void SaveSettings(TrackerDBContext dbContext)
    {
        updateSetting(dbContext, "DatabaseRetentionDays", DatabaseRetentionDays);
        updateSetting(dbContext, "ScreenshotRetentionDays", ScreenshotRetentionDays);
        updateSetting(dbContext, "DeleteScreenshots", DeleteScreenshots ? 1 : 0);
        updateSetting(dbContext, "DeleteTimeEntries", DeleteTimeEntries ? 1 : 0);
        dbContext.SaveChanges();
    }

    public static void SaveSettingString(
        TrackerDBContext dbContext,
        string settingName,
        string settingValue
    )
    {
        var dbSetting = dbContext.GlobalConfiguration.FirstOrDefault(s =>
            s.ConfigurationName == settingName
        );
        if (dbSetting == null)
        {
            dbSetting = new GlobalConfigurationDatabaseModel() { ConfigurationName = settingName, };
            dbContext.GlobalConfiguration.Add(dbSetting);
        }
        dbSetting.ConfigurationValue = settingValue;
        dbContext.SaveChanges();
    }

    private static void updateSetting(
        TrackerDBContext dbContext,
        string settingName,
        int newSettingValue
    )
    {
        var dbSetting = dbContext.GlobalConfiguration.FirstOrDefault(s =>
            s.ConfigurationName == settingName
        );
        if (dbSetting == null)
        {
            dbSetting = new GlobalConfigurationDatabaseModel() { ConfigurationName = settingName, };
            dbContext.GlobalConfiguration.Add(dbSetting);
        }
        dbSetting.ConfigurationValue = newSettingValue.ToString();
    }
}
