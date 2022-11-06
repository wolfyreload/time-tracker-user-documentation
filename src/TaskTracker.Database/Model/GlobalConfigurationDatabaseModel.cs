using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Database.Model;

[Table("GlobalConfiguration")]
public class GlobalConfigurationDatabaseModel
{
    [Required]
    [Key]
    public string ConfigurationName { get; set; } = null!;

    [Required]
    public string ConfigurationValue { get; set; } = null!;
}
