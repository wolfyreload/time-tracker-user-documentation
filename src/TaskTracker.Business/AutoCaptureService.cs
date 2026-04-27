using Microsoft.EntityFrameworkCore;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.AutoCapture;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public class AutoCaptureService
{
    private readonly TrackerDBContext _dbContext;

    public AutoCaptureService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<AutoCaptureListModel> GetAutoCaptureList()
    {
        var list = _dbContext
            .AutoCaptureTemplate.Select(a => new AutoCaptureListModel()
            {
                AutoCaptureID = a.AutoCaptureTemplateID,
                WindowName = a.WindowNameLike,
                ApplicationName = a.ApplicationNameLike,
                ClientName = a.ActivityNavigation.ProjectNavigation.ClientNavigation.ClientName,
                ProjectName = a.ActivityNavigation.ProjectNavigation.ProjectName,
                ActivityName = a.ActivityNavigation.ActivityName,
                TicketNumber = a.TicketNumberNavigation.TicketNumber,
                Description = a.DescriptionNavigation.TaskDescription,
            })
            .OrderBy(a => a.WindowName)
            .ThenBy(a => a.ApplicationName)
            .ThenBy(a => a.ClientName)
            .ThenBy(a => a.ProjectName)
            .ThenBy(a => a.ActivityName)
            .ToList();

        return list;
    }

    public void UpdateAutoCaptureItem(AutoCaptureEditModel model)
    {
        model.WindowName ??= "";
        model.ApplicationName ??= "";
        model.ClientName ??= "";
        model.ProjectName ??= "";
        model.ActivityName ??= "";
        model.TicketNumber ??= "";
        model.Description ??= "";

        var dbModel = _dbContext.AutoCaptureTemplate.FirstOrDefault(a =>
            a.AutoCaptureTemplateID == model.AutoCaptureID
        );
        if (dbModel == null)
        {
            dbModel = new AutoCaptureTemplateDatabaseModel();
            _dbContext.AutoCaptureTemplate.Add(dbModel);
        }

        var clientNavigation = CaptureHelper.GetDBClient(_dbContext, model.ClientName);
        var projectNavigation = CaptureHelper.GetDBProject(
            _dbContext,
            clientNavigation,
            model.ProjectName
        );
        var activityNavigation = CaptureHelper.GetDBActivity(
            _dbContext,
            clientNavigation,
            projectNavigation,
            model.ActivityName
        );
        var ticketNumberNavigation = CaptureHelper.GetDBTicketNumber(
            _dbContext,
            model.TicketNumber
        );
        var descriptionNavigation = CaptureHelper.GetDBTaskDescription(
            _dbContext,
            model.Description
        );

        dbModel.WindowNameLike = model.WindowName;
        dbModel.ApplicationNameLike = model.ApplicationName;
        dbModel.ActivityNavigation = activityNavigation;
        dbModel.TicketNumberNavigation = ticketNumberNavigation;
        dbModel.DescriptionNavigation = descriptionNavigation;

        captureUncapturedTimeWithAutoCaptureData(
            model,
            activityNavigation,
            ticketNumberNavigation,
            descriptionNavigation
        );

        _dbContext.SaveChanges();
    }

    private void captureUncapturedTimeWithAutoCaptureData(
        AutoCaptureEditModel model,
        ActivityDatabaseModel activityNavigation,
        TicketNumberDatabaseModel ticketNumberNavigation,
        TaskDescriptionDatabaseModel descriptionNavigation
    )
    {
        if (!string.IsNullOrWhiteSpace(model.FromDate))
        {
            var startDate = DateTime.Parse(model.FromDate);

            var blankActivity = _dbContext
                .Activity.Where(a =>
                    a.ActivityName == ""
                    && a.ProjectNavigation.ProjectName == ""
                    && a.ProjectNavigation.ClientNavigation.ClientName == ""
                )
                .FirstOrDefault();

            var dbTimeEntriesQuery = _dbContext
                .TimeCapture.Include(t => t.ActivityNavigation)
                .Include(t => t.WindowInformationNavigation)
                .Include(t => t.ApplicationInformationNavigation)
                .AsQueryable();

            dbTimeEntriesQuery = dbTimeEntriesQuery.Where(t => t.StartTime >= startDate);

            dbTimeEntriesQuery = dbTimeEntriesQuery.Where(t =>
                t.ActivityNavigation == null || t.ActivityNavigation == blankActivity
            );

            if (!string.IsNullOrWhiteSpace(model.WindowName))
                dbTimeEntriesQuery = dbTimeEntriesQuery.Where(t =>
                    t.WindowInformationNavigation.WindowName.Contains(model.WindowName)
                );

            if (!string.IsNullOrWhiteSpace(model.ApplicationName))
                dbTimeEntriesQuery = dbTimeEntriesQuery.Where(t =>
                    t.ApplicationInformationNavigation.ApplicationName.Contains(
                        model.ApplicationName
                    )
                );

            var dbTimeEntries = dbTimeEntriesQuery.ToArray();
            foreach (var entry in dbTimeEntries)
            {
                entry.ActivityNavigation = activityNavigation;
                entry.TicketNumberNavigation = ticketNumberNavigation;
                entry.DescriptionNavigation = descriptionNavigation;
            }
        }
    }

    public void DeleteAutoCaptureItem(int id)
    {
        var dbModel = _dbContext.AutoCaptureTemplate.Find(id);
        if (dbModel == null)
            return;

        _dbContext.AutoCaptureTemplate.Remove(dbModel);
        _dbContext.SaveChanges();
    }
}
