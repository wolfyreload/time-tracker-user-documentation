namespace TaskTracker.Business.Model.AutoCapture;

public class AutoCaptureListModel
{
    public int AutoCaptureID { get; set; }
    public string ApplicationName { get; init; } = null!;
    public string WindowName { get; init; } = null!;
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public string Description { get; set; } = null!;
}
