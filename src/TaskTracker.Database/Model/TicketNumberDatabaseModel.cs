using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("TicketNumber")]
[Index(nameof(TicketNumber))]
public class TicketNumberDatabaseModel
{
    [Key]
    public int TicketNumberID { get; set; }

    [Required]
    public string TicketNumber { get; set; } = null!;

    public DateTime DateAdded { get; set; } = DateTime.Now;
}
