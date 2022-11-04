using Microsoft.EntityFrameworkCore;
using TaskTracker.Business.Helpers;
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
        model.ClientName ??= "";
        model.ProjectName ??= "";
        model.ActivityName ??= "";
        model.TicketNumber ??= "";
        model.Description ??= "";

        model.ClientName = model.ClientName.Trim();
        model.ProjectName = model.ProjectName.Trim();
        model.ActivityName = model.ActivityName.Trim();
        model.TicketNumber = model.TicketNumber.Trim();
        model.Description = model.Description.Trim();

        var dbClient = getClient(model);
        var dbProject = getProject(dbClient, model);
        var dbActivity = getActivity(dbClient, dbProject, model);
        var dbDescription = getDescription(model);
        var dbTicketNumber = getTicketNumber(model);

        var timeEntryList = _dbContext.TimeCapture
            .Where(
                t =>
                    t.TimeCaptureID >= model.StartTimeCaptureID
                    && t.TimeCaptureID <= model.EndTimeCaptureID
            )
            .ToList();

        foreach (var timeEntry in timeEntryList)
        {
            timeEntry.TicketNumberNavigation = dbTicketNumber;
            timeEntry.DescriptionNavigation = dbDescription;
            timeEntry.ActivityNavigation = dbActivity;
        }

        _dbContext.SaveChanges();
    }

    private ClientDatabaseModel getClient(TimeCaptureEditModel model)
    {
        var dbClient = _dbContext.Client
            .Include(p => p.ProjectNavigationList)
            .ThenInclude(p => p.ActivityNavigationList)
            .FirstOrDefault(c => c.ClientName == model.ClientName);
        if (dbClient != null)
            return dbClient;
        dbClient = new ClientDatabaseModel() { ClientName = model.ClientName ?? "" };
        _dbContext.Client.Add(dbClient);
        return dbClient;
    }

    private ProjectDatabaseModel getProject(
        ClientDatabaseModel dbClient,
        TimeCaptureEditModel model
    )
    {
        var dbProject = dbClient.ProjectNavigationList.FirstOrDefault(
            p => p.ProjectName == model.ProjectName && p.ClientNavigation == dbClient
        );
        if (dbProject != null)
            return dbProject;
        dbProject = new ProjectDatabaseModel()
        {
            ProjectName = model.ProjectName ?? "",
            ClientNavigation = dbClient
        };
        _dbContext.Project.Add(dbProject);
        return dbProject;
    }

    private ActivityDatabaseModel getActivity(
        ClientDatabaseModel dbClient,
        ProjectDatabaseModel dbProject,
        TimeCaptureEditModel model
    )
    {
        var dbActivity = dbProject.ActivityNavigationList.FirstOrDefault(
            a =>
                a.ActivityName == model.ActivityName
                && a.ProjectNavigation == dbProject
                && a.ProjectNavigation.ClientNavigation == dbClient
        );
        if (dbActivity != null)
            return dbActivity;
        dbActivity = new ActivityDatabaseModel()
        {
            ActivityName = model.ActivityName ?? "",
            ProjectNavigation = dbProject
        };
        _dbContext.Activity.Add(dbActivity);
        return dbActivity;
    }

    private TaskDescriptionDatabaseModel getDescription(TimeCaptureEditModel model)
    {
        var hash = HashHelper.GetStringHash(model.Description ?? "");
        var dbDescription = _dbContext.TaskDescription.FirstOrDefault(t => t.Hash == hash);
        if (dbDescription != null)
            return dbDescription;
        dbDescription = new TaskDescriptionDatabaseModel()
        {
            TaskDescription = model.Description ?? "",
            Hash = hash
        };
        return dbDescription;
    }

    private TicketNumberDatabaseModel getTicketNumber(TimeCaptureEditModel model)
    {
        var dbTicketNumber = _dbContext.TicketNumber.FirstOrDefault(
            t => t.TicketNumber == model.TicketNumber
        );
        if (dbTicketNumber != null)
            return dbTicketNumber;
        dbTicketNumber = new TicketNumberDatabaseModel()
        {
            TicketNumber = model.TicketNumber ?? "",
        };
        return dbTicketNumber;
    }
}
