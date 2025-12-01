namespace TaskTracker.Business.Model.HourglassIntegration;

public class HourglassBulkTimeCaptureModel
{
    public int EntryID { get; set; }
    public required string ClientName { get; set; }
    public required string ProjectName { get; set; }
    public required string AllocationName { get; set; }
    public required string ActivityName { get; set; }
    public required string Billable { get; set; }
    public required string ExternalReferenceCode { get; set; }
    public required string Comment { get; set; }
    public int Minutes { get; set; }
    public bool IsAfterHours { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        var other = (HourglassBulkTimeCaptureModel)obj;
        return EntryID == other.EntryID
            && ClientName == other.ClientName
            && ProjectName == other.ProjectName
            && AllocationName == other.AllocationName
            && ActivityName == other.ActivityName
            && Billable == other.Billable
            && ExternalReferenceCode == other.ExternalReferenceCode
            && Comment == other.Comment
            && Minutes == other.Minutes
            && IsAfterHours == other.IsAfterHours;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            EntryID,
            ClientName,
            ProjectName,
            AllocationName,
            HashCode.Combine(
                ActivityName,
                Billable,
                ExternalReferenceCode,
                Comment,
                Minutes,
                IsAfterHours
            )
        );
    }

    public override string ToString()
    {
        return $"{ClientName}/{ProjectName}/{ActivityName}/{ExternalReferenceCode}/{Minutes}";
    }
}
