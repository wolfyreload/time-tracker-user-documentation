using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("WindowInformation")]
[Index(nameof(Hash))]
public class WindowInformationDatabaseModel
{
    [Key]
    public long WindowInformationID { get; set; }

    [Column(TypeName = "varchar(32)")]
    [StringLength(32)]
    [Required]
    public string Hash { get; set; } = null!;

    [Required]
    public string WindowName { get; set; } = null!;
}
