using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Model.TimeCaptureBulk;

public class TimeCaptureBulkItemModel
{
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public string TaskDescription { get; set; } = null!;
    
    public void CleanupModel()
    {
        ClientName ??= "";
        ProjectName ??= "";
        ActivityName ??= "";
        TicketNumber ??= "";
        TaskDescription ??= "";

        ClientName = ClientName.Trim();
        ProjectName = ProjectName.Trim();
        ActivityName = ActivityName.Trim();
        TicketNumber = TicketNumberHelper.ProcessTicketNumber(TicketNumber);
        TaskDescription = TaskDescription.Trim();
    }
}
