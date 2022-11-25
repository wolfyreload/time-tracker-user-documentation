namespace TaskTracker.Business.Model.Exclusion;

public class ExclusionEditModel
{
    public int ExclusionID { get; set; }
    public string? WindowNameLike { get; set; }
    public string? ApplicationNameLike { get; set; }
    public bool IsHideWindowName { get; set; }
    public bool IsHideApplicationName { get; set; }
    public bool IsHideScreenshot { get; set; }
}
