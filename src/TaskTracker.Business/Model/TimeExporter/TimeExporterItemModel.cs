namespace TaskTracker.Business.Model.TimeExporter;

public class TimeExporterItemModel
{
    public TimeExporterItemModel()
    {
        ItemList = new List<TimeExporterListModel>();
    }

    public List<TimeExporterListModel> ItemList { get; set; }
    public string TotalHours { get; set; } = null!;
}
