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

    public string[] GetTicketLookupList(
        string? clientName,
        string? projectName,
        string? activityName
    )
    {
        clientName ??= "";
        projectName ??= "";
        activityName ??= "";
        var list = _dbContext.TimeCapture
            .Where(
                t =>
                    t.ActivityNavigation!.ProjectNavigation.ClientNavigation.ClientName
                        == clientName
                    && t.ActivityNavigation.ProjectNavigation.ProjectName == projectName
                    && t.ActivityNavigation.ActivityName == activityName
            )
            .Select(t => t.TicketNumberNavigation.TicketNumber)
            .Distinct()
            .OrderBy(t => t)
            .ToArray();

        return list;
    }

    public string GetLastDescription(
        string? clientName,
        string? projectName,
        string? activityName,
        string? ticketNumber
    )
    {
        clientName ??= "";
        projectName ??= "";
        activityName ??= "";
        ticketNumber ??= "";
        var lastDescription = _dbContext.TimeCapture
            .Where(
                t =>
                    t.ActivityNavigation!.ProjectNavigation.ClientNavigation.ClientName
                        == clientName
                    && t.ActivityNavigation.ProjectNavigation.ProjectName == projectName
                    && t.ActivityNavigation.ActivityName == activityName
                    && t.TicketNumberNavigation.TicketNumber == ticketNumber
            )
            .OrderByDescending(t => t.StartTime)
            .Take(1)
            .Select(t => t.DescriptionNavigation.TaskDescription)
            .FirstOrDefault();
        lastDescription ??= "";

        return lastDescription;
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

        var dbClient = CaptureHelper.GetDBClient(_dbContext, model.ClientName);
        var dbProject = CaptureHelper.GetDBProject(_dbContext, dbClient, model.ProjectName);
        var dbActivity = CaptureHelper.GetDBActivity(
            _dbContext,
            dbClient,
            dbProject,
            model.ActivityName
        );
        var dbDescription = CaptureHelper.GetDBTaskDescription(_dbContext, model.Description);
        var dbTicketNumber = CaptureHelper.GetDBTicketNumber(_dbContext, model.TicketNumber);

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
}
