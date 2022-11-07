namespace TaskTracker.Business.Model.TimeSummary;

public class TimeSummaryItemModel
{
    public TimeSummaryItemModel()
    {
        ItemList = new List<TimeSummaryListModel>();
    }

    public List<TimeSummaryListModel> ItemList { get; set; }
    public string TotalHours { get; set; } = null!;
}
