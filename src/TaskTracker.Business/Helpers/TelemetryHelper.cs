using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using Serilog;
using TaskTracker.Business.Model.Telemetry;

namespace TaskTracker.Business.Helpers;

public static class TelemetryHelper
{
    public static string GetDefaultMacAddress()
    {
        try
        {
            var macAddresses = new Dictionary<string, long>();
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (
                    nic.OperationalStatus == OperationalStatus.Up
                    && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback
                )
                    macAddresses[nic.GetPhysicalAddress().ToString()] =
                        nic.GetIPStatistics().BytesSent + nic.GetIPStatistics().BytesReceived;
            }

            var maxMac = macAddresses.OrderByDescending(m => m.Value).FirstOrDefault();
            if (maxMac.Equals(default(KeyValuePair<string, long>)))
            {
                return "";
            }

            return maxMac.Key;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting MAC address");
        }

        return "";
    }

    public static string GetTimeZoneName()
    {
        return TimeZoneInfo.Local.StandardName;
    }

    public static void CaptureTelemetry(string controllerPath)
    {
        var telemetryModel = new TelemetryModel()
        {
            MacAddress = GlobalConfigurationSettings.MacAddress,
            TimeZoneName = GlobalConfigurationSettings.TimeZoneName,
            ControllerPath = controllerPath,
        };
        var telemetryModelString = JsonSerializer.Serialize(telemetryModel);
        Task.Run(() =>
        {
            using var client = new HttpClient();
            var content = new StringContent(
                telemetryModelString,
                Encoding.UTF8,
                "application/json"
            );
            _ = client
                .PostAsync(
                    new Uri("https://timetracker-telemetry.azurewebsites.net/api/Telemetry"),
                    content
                )
                .Result;
        });
    }
}
