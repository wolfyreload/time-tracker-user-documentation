using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("TimeCapture")]
[Index(nameof(StartTime))]
public class TimeCaptureDatabaseModel
{
    [Key]
    public long TimeCaptureID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public long WindowTitleInformationID { get; set; }
    public long ApplicationInformationID { get; set; }
    public string? ScreenshotPath { get; set; }

    [ForeignKey(nameof(WindowTitleInformationID))]
    public virtual WindowInformationDatabaseModel WindowInformationNavigation { get; set; }
    [ForeignKey(nameof(ApplicationInformationID))]
    public virtual ApplicationInformationDatabaseModel ApplicationInformationNavigation { get; set; }
}