using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.TimeCaptureBulk;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class CaptureTimeBulkService
{
    private readonly TrackerDBContext _dbContext;

    public CaptureTimeBulkService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void BulkUpdateTimeCapture(TimeCaptureBulkUpdateModel model)
    {
        var oldValues = model.OldValues;
        var newValues = model.NewValues;
        newValues.CleanupModel();
        
        var startDate = DateTime.Parse(model.Date);
        var endDate = startDate.AddDays(1);
        var dbTimeList = _dbContext.TimeCapture
            .Where(
                t =>
                    t.DescriptionNavigation.TaskDescription == oldValues.TaskDescription
                    && t.ActivityNavigation!.ActivityName == oldValues.ActivityName
                    && t.ActivityNavigation.ProjectNavigation.ProjectName == oldValues.ProjectName
                    && t.ActivityNavigation.ProjectNavigation.ClientNavigation.ClientName
                        == oldValues.ClientName
                    && t.TicketNumberNavigation.TicketNumber == oldValues.TicketNumber
                    && startDate <= t.StartTime
                    && t.EndTime <= endDate
            )
            .ToArray();

        var dbClient = CaptureHelper.GetDBClient(_dbContext, newValues.ClientName);
        var dbProject = CaptureHelper.GetDBProject(_dbContext, dbClient, newValues.ProjectName);
        var dbActivity = CaptureHelper.GetDBActivity(
            _dbContext,
            dbClient,
            dbProject,
            newValues.ActivityName
        );
        var dbTicketNumber = CaptureHelper.GetDBTicketNumber(_dbContext, newValues.TicketNumber);
        var dbTaskDescription = CaptureHelper.GetDBTaskDescription(
            _dbContext,
            newValues.TaskDescription
        );

        foreach (var dbTime in dbTimeList)
        {
            dbTime.ActivityNavigation = dbActivity;
            dbTime.TicketNumberNavigation = dbTicketNumber;
            dbTime.DescriptionNavigation = dbTaskDescription;
        }

        _dbContext.SaveChanges();
    }

    public void BulkDeleteTimeCapture(TimeCaptureBulkDeleteModel model)
    {
        var startDate = DateTime.Parse(model.Date);
        var endDate = startDate.AddDays(1);
        var dbTimeList = _dbContext.TimeCapture
            .Where(
                t =>
                    t.DescriptionNavigation.TaskDescription == model.TaskDescription
                    && t.ActivityNavigation!.ActivityName == model.ActivityName
                    && t.ActivityNavigation.ProjectNavigation.ProjectName == model.ProjectName
                    && t.ActivityNavigation.ProjectNavigation.ClientNavigation.ClientName
                        == model.ClientName
                    && t.TicketNumberNavigation.TicketNumber == model.TicketNumber
                    && startDate <= t.StartTime
                    && t.EndTime <= endDate
            )
            .ToArray();

        var dbClient = CaptureHelper.GetDBClient(_dbContext, "");
        var dbProject = CaptureHelper.GetDBProject(_dbContext, dbClient, "");
        var dbActivity = CaptureHelper.GetDBActivity(_dbContext, dbClient, dbProject, "");
        var dbTicketNumber = CaptureHelper.GetDBTicketNumber(_dbContext, "");
        var dbTaskDescription = CaptureHelper.GetDBTaskDescription(_dbContext, "");

        foreach (var dbTime in dbTimeList)
        {
            dbTime.ActivityNavigation = dbActivity;
            dbTime.TicketNumberNavigation = dbTicketNumber;
            dbTime.DescriptionNavigation = dbTaskDescription;
        }

        _dbContext.SaveChanges();
    }
}
