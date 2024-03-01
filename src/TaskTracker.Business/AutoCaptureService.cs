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
        var list = _dbContext.AutoCaptureTemplate
            .Select(
                a =>
                    new AutoCaptureListModel()
                    {
                        AutoCaptureID = a.AutoCaptureTemplateID,
                        WindowName = a.WindowNameLike,
                        ApplicationName = a.ApplicationNameLike,
                        ClientName = a.ActivityNavigation
                            .ProjectNavigation
                            .ClientNavigation
                            .ClientName,
                        ProjectName = a.ActivityNavigation.ProjectNavigation.ProjectName,
                        ActivityName = a.ActivityNavigation.ActivityName,
                        TicketNumber = a.TicketNumberNavigation.TicketNumber,
                        Description = a.DescriptionNavigation.TaskDescription
                    }
            )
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

        var dbModel = _dbContext.AutoCaptureTemplate.FirstOrDefault(
            a => a.AutoCaptureTemplateID == model.AutoCaptureID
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

        _dbContext.SaveChanges();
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
