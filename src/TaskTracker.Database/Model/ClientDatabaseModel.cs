using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TaskTracker.Database.Model;

[Table("Client")]
[Index(nameof(ClientName))]
public class ClientDatabaseModel
{
    public ClientDatabaseModel()
    {
        ProjectNavigationList = new HashSet<ProjectDatabaseModel>();
    }

    [Key]
    public int ClientID { get; set; }

    public string ClientName { get; set; } = null!;
    public DateTime DateAdded { get; set; } = DateTime.Now;

    public HashSet<ProjectDatabaseModel> ProjectNavigationList { get; set; }
}
