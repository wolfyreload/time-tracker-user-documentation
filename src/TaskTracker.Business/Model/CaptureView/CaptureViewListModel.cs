// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace TaskTracker.Business.Model.CaptureView;

public class CaptureViewListModel
{
    public long TimeCaptureID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ApplicationName { get; init; } = null!;
    public string WindowName { get; init; } = null!;
    public long TimeInMinutes { get; set; }
}
