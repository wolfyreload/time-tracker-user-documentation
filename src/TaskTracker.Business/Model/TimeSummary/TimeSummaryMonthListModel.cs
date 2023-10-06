namespace TaskTracker.Business.Model.TimeSummary;

public class TimeSummaryMonthListModel
{
    public string ClientName { get; set; } = null!;
    public string ProjectName { get; set; } = null!;
    public string ActivityName { get; set; } = null!;
    public string TicketNumber { get; set; } = null!;
    public string StartTime { get; set; } = null!;
    public string TaskDescription { get; set; } = null!;
    public int TimeTakenInMinutes { get; set; }
    public string TimeTakenInHoursFormat { get; set; } = null!;
    public int TimeTakenInMinutesRounded { get; set; }
    public string TimeTakenInHoursRoundedFormat { get; set; } = null!;
}
