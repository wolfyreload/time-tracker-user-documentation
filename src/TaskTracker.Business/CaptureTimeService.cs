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
        var list = _dbContext.Activity
            .Select(
                p =>
                    new ProjectInformationList()
                    {
                        ClientName = p.ProjectNavigation.ClientNavigation.ClientName,
                        ProjectName = p.ProjectNavigation.ProjectName,
                        ActivityName = p.ActivityName
                    }
            )
            .OrderBy(a => a.ClientName)
            .ThenBy(b => b.ProjectName)
            .ThenBy(b => b.ActivityName)
            .ToList();

        return list;
    }

    public void UpdateTimeCapture(TimeCaptureEditModel model)
    {
        var dbClient = getClient(model);
        var dbProject = getProject(dbClient, model);
        var dbActivity = getActivity(dbProject, model);

        var timeEntryList = _dbContext.TimeCapture
            .Where(
                t =>
                    t.TimeCaptureID >= model.StartTimeCaptureID
                    && t.TimeCaptureID <= model.EndTimeCaptureID
            )
            .ToList();

        foreach (var timeEntry in timeEntryList)
        {
            timeEntry.TicketNumber = model.TicketNumber;
            timeEntry.TaskDescription = model.Description;
            timeEntry.ActivityNavigation = dbActivity;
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

    private ActivityDatabaseModel getActivity(
        ProjectDatabaseModel dbProject,
        TimeCaptureEditModel model
    )
    {
        var dbActivity = dbProject.ActivityNavigationList.FirstOrDefault(
            a => a.ActivityName == model.ActivityName
        );
        if (dbActivity != null)
            return dbActivity;
        dbActivity = new ActivityDatabaseModel()
        {
            ActivityName = model.ActivityName,
            ProjectNavigation = dbProject
        };
        _dbContext.Activity.Add(dbActivity);

        return dbActivity;
    }
}
