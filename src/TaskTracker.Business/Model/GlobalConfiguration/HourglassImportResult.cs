namespace TaskTracker.Business.Model.GlobalConfiguration;

public class HourglassImportResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ImportedCount { get; set; }
}
