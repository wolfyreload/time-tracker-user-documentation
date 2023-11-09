namespace TaskTracker.Business.Model.Telemetry;

public class TelemetryModel
{
    public string MacAddress { get; set; } = null!;
    public string TimeZoneName { get; set; } = null!;
    public string ControllerPath { get; set; } = null!;
}
