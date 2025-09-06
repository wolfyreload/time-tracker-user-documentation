using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("Project")]
[Index(nameof(ProjectName))]
public class ProjectDatabaseModel
{
    public ProjectDatabaseModel()
    {
        ActivityNavigationList = new HashSet<ActivityDatabaseModel>();
    }

    [Key]
    public int ProjectID { get; set; }
    public int ClientID { get; set; }
    public string ProjectName { get; set; } = null!;
    public DateTime DateAdded { get; set; } = DateTime.Now;

    [ForeignKey((nameof(ClientID)))]
    public virtual ClientDatabaseModel ClientNavigation { get; set; } = null!;

    public HashSet<ActivityDatabaseModel> ActivityNavigationList { get; set; }
}
