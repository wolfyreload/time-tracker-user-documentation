namespace TaskTracker.Business.Model.CaptureView;

public class CaptureViewListModel
{
    public long TimeCaptureID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string ApplicationName { get; set; }
    public string WindowName { get; set; }
    public long TimeInMinutes { get; set; }
}