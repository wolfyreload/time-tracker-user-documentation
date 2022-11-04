using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("TimeCapture")]
[Index(nameof(StartTime))]
public sealed class TimeCaptureDatabaseModel
{
    [Key]
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public long TimeCaptureID { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; set; }
    public long WindowTitleInformationID { get; set; }
    public long ApplicationInformationID { get; set; }
    public int? ActivityID { get; set; }
    public int TicketNumberID { get; set; }
    public int DescriptionID { get; set; }
    public string? TicketNumber { get; set; }
    public string? TaskDescription { get; set; }
    public string? ScreenshotPath { get; init; }

    [ForeignKey(nameof(WindowTitleInformationID))]
    public WindowInformationDatabaseModel WindowInformationNavigation { get; init; } = null!;

    [ForeignKey(nameof(ApplicationInformationID))]
    public ApplicationInformationDatabaseModel ApplicationInformationNavigation { get; init; } =
        null!;

    [ForeignKey(nameof(ActivityID))]
    public ActivityDatabaseModel? ActivityNavigation { get; set; }

    [ForeignKey(nameof(DescriptionID))]
    public TaskDescriptionDatabaseModel DescriptionNavigation { get; set; } = null!;

    [ForeignKey(nameof(TicketNumberID))]
    public TicketNumberDatabaseModel TicketNumberNavigation { get; set; } = null!;
}
