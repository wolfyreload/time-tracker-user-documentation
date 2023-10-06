using Dapper;
using Microsoft.Data.Sqlite;
using Serilog;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public static class GlobalConfigurationSettings
{
    public static int ScreenPollIntervalInSeconds { get; set; }
    public static int NoActivityThresholdInSeconds { get; set; }
    public static int IdleTimeThresholdSeconds { get; set; }
    public static string ConnectionString { get; private set; } = "Data Source=time-tracker.db";
    public static string? UserDataPath { get; set; }
    public static bool IsAutoStartEnabled { get; set; }
    public static DateTime BetaEndDate { get; set; }
    public static int RoundUpMinutes { get; set; }
    public static int RoundByMinutes { get; set; }

    public static void Load(string connectionString)
    {
        ConnectionString = connectionString;
        using var conn = new SqliteConnection(ConnectionString);
        try
        {
            var settingList = conn.Query<GlobalConfigurationDatabaseModel>(
                    @"
                        SELECT ConfigurationName, ConfigurationValue
                        FROM GlobalConfiguration
                    "
                )
                .ToList();
            ScreenPollIntervalInSeconds = GetSettingInt(
                settingList,
                "ScreenPollIntervalInSeconds",
                180
            );
            NoActivityThresholdInSeconds = GetSettingInt(
                settingList,
                "NoActivityThresholdInSeconds",
                180
            );
            IdleTimeThresholdSeconds = GetSettingInt(settingList, "IdleTimeThresholdSeconds", 300);
            IsAutoStartEnabled = GetSettingInt(settingList, "IsAutoStartEnabled", 0) == 1;
            RoundUpMinutes = GetSettingInt(settingList, "RoundUpMinutes", 10);
            RoundByMinutes = GetSettingInt(settingList, "RoundByMinutes", 15);
        }
        catch (SqliteException ex)
        {
            Log.Error(ex, "Failed to read config settings from database, using default settings");
            ScreenPollIntervalInSeconds = 60;
            NoActivityThresholdInSeconds = 180;
            IdleTimeThresholdSeconds = 300;
            RoundUpMinutes = 15;
            RoundByMinutes = 10;
        }
    }

    public static int GetSettingInt(
        IEnumerable<GlobalConfigurationDatabaseModel> settingList,
        string settingName,
        int defaultValue
    )
    {
        var setting = settingList.FirstOrDefault(s => s.ConfigurationName == settingName);
        if (setting == null)
            return defaultValue;
        var hasConverted = int.TryParse(setting.ConfigurationValue, out var result);
        if (hasConverted)
            return result;
        Log.Error($"Failed to convert setting '{settingName}' from database, using default value");
        return defaultValue;
    }

    public static void SaveSettings(TrackerDBContext dbContext)
    {
        var settingList = dbContext.GlobalConfiguration.ToList();
        updateSetting(settingList, "ScreenPollIntervalInSeconds", ScreenPollIntervalInSeconds);
        updateSetting(settingList, "NoActivityThresholdInSeconds", NoActivityThresholdInSeconds);
        updateSetting(settingList, "IdleTimeThresholdSeconds", IdleTimeThresholdSeconds);
        updateSetting(settingList, "IsAutoStartEnabled", IsAutoStartEnabled ? 1 : 0);
        updateSetting(settingList, "RoundUpMinutes", RoundUpMinutes);
        updateSetting(settingList, "RoundByMinutes", RoundByMinutes);
        dbContext.SaveChanges();
    }

    private static void updateSetting(
        List<GlobalConfigurationDatabaseModel> settingList,
        string settingName,
        int newSettingValue
    )
    {
        var dbSetting = settingList.FirstOrDefault(s => s.ConfigurationName == settingName);
        if (dbSetting == null)
            throw new Exception($"Invalid configuration setting '{settingName}'");
        dbSetting.ConfigurationValue = newSettingValue.ToString();
    }
}
