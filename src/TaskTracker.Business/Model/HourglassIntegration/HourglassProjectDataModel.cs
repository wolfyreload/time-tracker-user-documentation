namespace TaskTracker.Business.Model.HourglassIntegration;

public class HourglassProjectDataModel
{
    public int ProjectID { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public int AllocationID { get; set; }
    public string AllocationName { get; set; } = string.Empty;
    public int ActivityID { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public bool IsExternalReferenceRequired { get; set; }
    public bool IsCommentRequired { get; set; }
    public int MinimumTime { get; set; }
    public int MinimumTimeIncrement { get; set; }
    public bool IsBillable { get; set; }
    public bool IsAfterHoursAvailable { get; set; }
    
    public override string ToString()
    {
        return $"{ClientName}/{ProjectName}/{ActivityName}";
    }
}
