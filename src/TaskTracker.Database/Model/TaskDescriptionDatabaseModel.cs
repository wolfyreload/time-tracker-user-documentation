using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("TaskDescription")]
[Index(nameof(Hash))]
public class TaskDescriptionDatabaseModel
{
    [Key]
    public int DescriptionID { get; set; }

    [Column(TypeName = "varchar(32)")]
    [StringLength(32)]
    [Required]
    public string Hash { get; set; } = null!;

    [Required]
    public string TaskDescription { get; set; } = null!;

    public DateTime DateAdded { get; set; } = DateTime.Now;
}
