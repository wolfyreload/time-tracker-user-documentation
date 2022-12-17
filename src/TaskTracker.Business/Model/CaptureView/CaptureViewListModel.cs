// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace TaskTracker.Business.Model.CaptureView;

public class CaptureViewListModel
{
    public long TimeCaptureID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ApplicationName { get; init; } = null!;
    public string WindowName { get; init; } = null!;
    public double TimeInMinutes { get; set; }
    public string? ClientName { get; set; }
    public string? ProjectName { get; set; }
    public string? TicketNumber { get; set; }
    public string? Description { get; set; }
    public string? ActivityName { get; set; }
    public bool SearchMatches { get; set; }
}
