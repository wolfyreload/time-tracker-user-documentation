namespace TaskTracker.Business.Model.TimeSummary;

public class TimeExporterMonthInternalListModel
{
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public int TimeTakenInMinutes { get; set; }
    public string TimeTakenInHoursFormat { get; set; } = null!;
}
