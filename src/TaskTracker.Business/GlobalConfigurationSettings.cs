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
    public static string Theme { get; set; } = "System";
    public static string MacAddress { get; set; } = "";
    public static string TimeZoneName { get; set; } = "";

    private static readonly HashSet<string> AllowedThemes = new(StringComparer.OrdinalIgnoreCase)
    {
        "System",
        "Light",
        "Dark",
    };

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
            Theme = NormalizeTheme(GetSettingString(settingList, "Theme", "System"));
        }
        catch (SqliteException ex)
        {
            Log.Error(ex, "Failed to read config settings from database, using default settings");
            ScreenPollIntervalInSeconds = 60;
            NoActivityThresholdInSeconds = 180;
            IdleTimeThresholdSeconds = 300;
            RoundUpMinutes = 15;
            RoundByMinutes = 10;
            Theme = "System";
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

    public static string GetSettingString(
        IEnumerable<GlobalConfigurationDatabaseModel> settingList,
        string settingName,
        string defaultValue
    )
    {
        var setting = settingList.FirstOrDefault(s => s.ConfigurationName == settingName);
        return string.IsNullOrWhiteSpace(setting?.ConfigurationValue)
            ? defaultValue
            : setting.ConfigurationValue;
    }

    public static string NormalizeTheme(string? theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
            return "System";

        var match = AllowedThemes.FirstOrDefault(t =>
            t.Equals(theme.Trim(), StringComparison.OrdinalIgnoreCase)
        );
        return match ?? "System";
    }

    public static void SaveSettings(TrackerDBContext dbContext)
    {
        updateSetting(dbContext, "ScreenPollIntervalInSeconds", ScreenPollIntervalInSeconds);
        updateSetting(dbContext, "NoActivityThresholdInSeconds", NoActivityThresholdInSeconds);
        updateSetting(dbContext, "IdleTimeThresholdSeconds", IdleTimeThresholdSeconds);
        updateSetting(dbContext, "IsAutoStartEnabled", IsAutoStartEnabled ? 1 : 0);
        updateSetting(dbContext, "RoundUpMinutes", RoundUpMinutes);
        updateSetting(dbContext, "RoundByMinutes", RoundByMinutes);
        updateSetting(dbContext, "Theme", NormalizeTheme(Theme));
        dbContext.SaveChanges();
    }

    private static void updateSetting(
        TrackerDBContext dbContext,
        string settingName,
        int newSettingValue
    )
    {
        updateSetting(dbContext, settingName, newSettingValue.ToString());
    }

    private static void updateSetting(
        TrackerDBContext dbContext,
        string settingName,
        string newSettingValue
    )
    {
        var dbSetting = dbContext.GlobalConfiguration.FirstOrDefault(s =>
            s.ConfigurationName == settingName
        );
        if (dbSetting == null)
        {
            dbSetting = new GlobalConfigurationDatabaseModel() { ConfigurationName = settingName };
            dbContext.GlobalConfiguration.Add(dbSetting);
        }
        dbSetting.ConfigurationValue = newSettingValue;
    }
}
