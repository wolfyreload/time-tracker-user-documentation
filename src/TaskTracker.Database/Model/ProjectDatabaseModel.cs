using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("Project")]
[Index(nameof(ProjectName))]
public class ProjectDatabaseModel
{
    [Key]
    public int ProjectID { get; set; }
    public int ClientID { get; set; }
    public string ProjectName { get; set; } = null!;

    [ForeignKey((nameof(ClientID)))]
    public virtual ClientDatabaseModel ClientNavigation { get; set; } = null!;
}
