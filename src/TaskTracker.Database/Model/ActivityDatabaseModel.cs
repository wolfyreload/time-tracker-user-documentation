using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("Activity")]
[Index(nameof(ActivityName))]
public class ActivityDatabaseModel
{
    [Key]
    public int ActivityID { get; set; }
    public int ProjectID { get; set; }
    public string ActivityName { get; set; } = null!;
    public DateTime DateAdded { get; set; } = DateTime.Now;

    [ForeignKey((nameof(ProjectID)))]
    public virtual ProjectDatabaseModel ProjectNavigation { get; set; } = null!;
}
