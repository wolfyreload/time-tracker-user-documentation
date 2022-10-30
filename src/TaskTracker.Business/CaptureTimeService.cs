using TaskTracker.Business.Model.TimeCapture;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public class CaptureTimeService
{
    private readonly TrackerDBContext _dbContext;

    public CaptureTimeService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<ProjectInformationList> GetProjectInformationList()
    {
        var list = _dbContext.Project
            .Select(
                p =>
                    new ProjectInformationList()
                    {
                        ClientName = p.ClientNavigation.ClientName,
                        ProjectName = p.ProjectName
                    }
            )
            .OrderBy(a => a.ClientName)
            .ThenBy(b => b.ProjectName)
            .ToList();

        return list;
    }

    public void UpdateTimeCapture(TimeCaptureEditModel model)
    {
        var dbClient = getClient(model);
        var dbProject = getProject(dbClient, model);

        var timeEntryList = _dbContext.TimeCapture
            .Where(
                t =>
                    t.TimeCaptureID >= model.StartTimeCaptureID
                    && t.TimeCaptureID <= model.EndTimeCaptureID
            )
            .ToList();

        foreach (var timeEntry in timeEntryList)
        {
            timeEntry.ProjectNavigation = dbProject;
            timeEntry.TicketNumber = model.TicketNumber;
            timeEntry.TaskDescription = model.Description;
        }

        _dbContext.SaveChanges();
    }

    private ClientDatabaseModel getClient(TimeCaptureEditModel model)
    {
        var dbClient = _dbContext.Client.FirstOrDefault(c => c.ClientName == model.ClientName);
        if (dbClient != null)
            return dbClient;
        dbClient = new ClientDatabaseModel() { ClientName = model.ClientName };
        _dbContext.Client.Add(dbClient);

        return dbClient;
    }

    private ProjectDatabaseModel getProject(
        ClientDatabaseModel dbClient,
        TimeCaptureEditModel model
    )
    {
        var dbProject = dbClient.ProjectNavigationList.FirstOrDefault(
            p => p.ProjectName == model.ProjectName
        );
        if (dbProject != null)
            return dbProject;
        dbProject = new ProjectDatabaseModel()
        {
            ProjectName = model.ProjectName,
            ClientNavigation = dbClient
        };
        _dbContext.Project.Add(dbProject);

        return dbProject;
    }
}
