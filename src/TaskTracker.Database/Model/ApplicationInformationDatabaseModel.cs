using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("ApplicationInformation")]
[Index(nameof(Hash))]
public class ApplicationInformationDatabaseModel
{
    [Key]
    public long ApplicationInformationID { get; set; }
    [StringLength(32)]
    [Column(TypeName = "varchar(32)")]
    [Required]
    public string Hash { get; set; } = null!;

    [Required]
    public string ApplicationName { get; set; } = null!;

    [Required]
    public string ApplicationPath { get; set; } = null!;
}