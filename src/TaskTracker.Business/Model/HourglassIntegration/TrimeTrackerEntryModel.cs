using TaskTracker.Business.Model.HourglassIntegration;

public class TrimeTrackerEntryModel
{
    public TrimeTrackerEntryModel()
    {
        ModelList = [];
    }

    public HourglassBulkTimeCaptureModel[] ModelList { get; set; }
    public int CountNotFoundInHourglass { get; internal set; }
    public int CountAlreadyInHourglass { get; internal set; }
    public int CountInsertedInHourglass { get; internal set; }
}
