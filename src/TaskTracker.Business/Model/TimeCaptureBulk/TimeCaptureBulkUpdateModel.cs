namespace TaskTracker.Business.Model.TimeCaptureBulk;

public class TimeCaptureBulkUpdateModel
{
    public TimeCaptureBulkUpdateModel()
    {
        OldValues = new TimeCaptureBulkDeleteModel();
        NewValues = new TimeCaptureBulkDeleteModel();
    }

    public string Date { get; set; } = null!;
    public TimeCaptureBulkItemModel OldValues { get; set; }
    public TimeCaptureBulkItemModel NewValues { get; set; }
}
