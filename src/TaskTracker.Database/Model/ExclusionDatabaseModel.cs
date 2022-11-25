using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Database.Model;

[Table("Exclusion")]
public class ExclusionDatabaseModel
{
    [Key]
    public int ExclusionID { get; set; }

    public string WindowNameLike { get; set; } = null!;
    public string ApplicationNameLike { get; set; } = null!;
    public bool IsHideWindowName { get; set; }
    public bool IsHideApplicationName { get; set; }
    public bool IsHideScreenshot { get; set; }
}
