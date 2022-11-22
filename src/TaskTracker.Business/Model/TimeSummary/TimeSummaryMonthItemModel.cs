namespace TaskTracker.Business.Model.TimeSummary;

public class TimeSummaryMonthItemModel
{
    public TimeSummaryMonthItemModel()
    {
        ItemList = new List<TimeSummaryMonthListModel>();
    }

    public List<TimeSummaryMonthListModel> ItemList { get; set; }
    public string TotalHours { get; set; } = null!;
}
