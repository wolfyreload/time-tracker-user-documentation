namespace TaskTracker.Business.Model.TimeCaptureBulk;

public class TimeCaptureBulkDeleteModel
{
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public string TaskDescription { get; set; } = null!;
}
