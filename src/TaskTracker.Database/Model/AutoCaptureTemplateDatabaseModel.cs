using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Database.Model;

[Table("AutoCaptureTemplate")]
public class AutoCaptureTemplateDatabaseModel
{
    [Key]
    public int AutoCaptureTemplateID { get; set; }
    public string WindowNameLike { get; set; } = null!;
    public string ApplicationNameLike { get; set; } = null!;
    public int ActivityID { get; set; }
    public int TicketNumberID { get; set; }
    public int DescriptionID { get; set; }

    [ForeignKey(nameof(ActivityID))]
    public ActivityDatabaseModel ActivityNavigation { get; set; }

    [ForeignKey(nameof(TicketNumberID))]
    public TicketNumberDatabaseModel TicketNumberNavigation { get; set; }

    [ForeignKey(nameof(DescriptionID))]
    public TaskDescriptionDatabaseModel DescriptionNavigation { get; set; }
}
