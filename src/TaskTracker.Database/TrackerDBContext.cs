using Microsoft.EntityFrameworkCore;
using TaskTracker.Database.Model;

namespace TaskTracker.Database;

public class TrackerDBContext: DbContext
{
   public DbSet<TimeCaptureDatabaseModel> TimeCapture { get; set; }
   public DbSet<WindowInformationDatabaseModel> WindowInformation { get; set; }
   public DbSet<ApplicationInformationDatabaseModel> ApplicationInformation { get; set; }
   
   public TrackerDBContext(DbContextOptions<TrackerDBContext> options)
      : base(options)
   {
   }

   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      
   }
}