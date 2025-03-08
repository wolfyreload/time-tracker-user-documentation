using Dapper;
using Microsoft.Data.Sqlite;
using Serilog;
using TaskTracker.Business;
using TaskTracker.Database.Model;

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
        DeleteScreenshots = GetSettingString("DeleteScreenshots", "1") == "1";
        DeleteTimeEntries = GetSettingString("DeleteTimeEntries", "1") == "1";
    }

     public static string GetSettingString(
        string settingName,
        string defaultValue)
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
}
