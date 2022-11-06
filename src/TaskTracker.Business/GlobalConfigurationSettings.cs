using Dapper;
using Microsoft.Data.Sqlite;
using Serilog;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public static class GlobalConfigurationSettings
{
    public static int ScreenPollIntervalInSeconds { get; private set; }
    public static int NoActivityThresholdInSeconds { get; private set; }
    public static long IdleTimeThresholdSeconds { get; private set; }
    public static string ConnectionString { get; private set; } = "Data Source=time-tracker.db";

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
            ScreenPollIntervalInSeconds = getSettingInt(
                settingList,
                "ScreenPollIntervalInSeconds",
                60
            );
            NoActivityThresholdInSeconds = getSettingInt(
                settingList,
                "NoActivityThresholdInSeconds",
                180
            );
            IdleTimeThresholdSeconds = getSettingInt(
                settingList,
                "IdleTimeThresholdSeconds",
                300
            );
        }
        catch (SqliteException ex)
        {
            Log.Error(ex, "Failed to read config settings from database, using default settings");
            ScreenPollIntervalInSeconds = 60;
            NoActivityThresholdInSeconds = 180;
            IdleTimeThresholdSeconds = 300;
        }
    }

    private static int getSettingInt(
        IEnumerable<GlobalConfigurationDatabaseModel> settingList,
        string settingName,
        int defaultValue
    )
    {
        var setting = settingList.FirstOrDefault(s => s.ConfigurationName == settingName);
        if (setting == null)
            return defaultValue;
        var hasConverted = int.TryParse(setting.ConfigurationValue, out var result);
        if (hasConverted) return result;
        Log.Error($"Failed to convert setting '{settingName}' from database, using default value");
        return defaultValue;

    }
}
