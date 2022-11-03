namespace TaskTracker.Business.Model.TimeExporter;

public class TimeExporterInternalListModel
{
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public string TaskDescription { get; set; } = null!;
    public int TimeTakenInMinutes { get; set; }
    public string TimeTakenInHoursFormat { get; set; } = null!;
}
