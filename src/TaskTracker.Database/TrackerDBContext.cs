using Microsoft.EntityFrameworkCore;
using TaskTracker.Database.Model;

// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace TaskTracker.Database;

public class TrackerDBContext : DbContext
{
    public DbSet<TimeCaptureDatabaseModel> TimeCapture { get; set; } = null!;
    public DbSet<WindowInformationDatabaseModel> WindowInformation { get; set; } = null!;
    public DbSet<ApplicationInformationDatabaseModel> ApplicationInformation { get; set; } = null!;
    public DbSet<ProjectDatabaseModel> Project { get; set; } = null!;
    public DbSet<ClientDatabaseModel> Client { get; set; } = null!;
    public DbSet<ActivityDatabaseModel> Activity { get; set; } = null!;
    public DbSet<ExclusionDatabaseModel> Exclusion { get; set; } = null!;
    public DbSet<AutoCaptureTemplateDatabaseModel> AutoCaptureTemplate { get; set; } = null!;
    public DbSet<TaskDescriptionDatabaseModel> TaskDescription { get; set; } = null!;
    public DbSet<TicketNumberDatabaseModel> TicketNumber { get; set; } = null!;
    public DbSet<GlobalConfigurationDatabaseModel> GlobalConfiguration { get; set; } = null!;

    public TrackerDBContext(DbContextOptions<TrackerDBContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<GlobalConfigurationDatabaseModel>()
            .HasData(
                new List<GlobalConfigurationDatabaseModel>()
                {
                    new()
                    {
                        ConfigurationName = "ScreenPollIntervalInSeconds",
                        ConfigurationValue = "60",
                    },
                    new()
                    {
                        ConfigurationName = "NoActivityThresholdInSeconds",
                        ConfigurationValue = "180",
                    },
                    new()
                    {
                        ConfigurationName = "IdleTimeThresholdSeconds",
                        ConfigurationValue = "300",
                    },
                    new() { ConfigurationName = "IsAutoStartEnabled", ConfigurationValue = "0" },
                }
            );
    }
}
