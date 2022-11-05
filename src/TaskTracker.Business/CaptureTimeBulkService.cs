using Microsoft.EntityFrameworkCore;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model.TimeCapture;
using TaskTracker.Business.Model.TimeCaptureBulk;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public class CaptureTimeBulkService
{
    private readonly TrackerDBContext _dbContext;

    public CaptureTimeBulkService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void BulkDeleteTimeCapture(TimeCaptureBulkDeleteModel model)
    {
        var startDate = DateTime.Parse(model.Date);
        var endDate = startDate.AddDays(1);
        var dbTimeList = _dbContext.TimeCapture.Where(
            t =>
                t.DescriptionNavigation.TaskDescription == model.TaskDescription
                && t.ActivityNavigation!.ActivityName == model.ActivityName
                && t.ActivityNavigation.ProjectNavigation.ProjectName == model.ProjectName
                && t.ActivityNavigation.ProjectNavigation.ClientNavigation.ClientName
                    == model.ClientName
                && t.TicketNumberNavigation.TicketNumber == model.TicketNumber
                && startDate <= t.StartTime
                && t.EndTime <= endDate
        );

        var dbActivity =
            _dbContext.Activity.FirstOrDefault(a => a.ActivityName == "")
            ?? new ActivityDatabaseModel() { ActivityName = "", };
        var dbTicketNumber =
            _dbContext.TicketNumber.FirstOrDefault(a => a.TicketNumber == "")
            ?? new TicketNumberDatabaseModel() { TicketNumber = "" };
        var dbTaskDescription =
            _dbContext.TaskDescription.FirstOrDefault(a => a.TaskDescription == "")
            ?? new TaskDescriptionDatabaseModel()
            {
                TaskDescription = "",
                Hash = HashHelper.GetStringHash("")
            };

        foreach (var dbTime in dbTimeList)
        {
            dbTime.ActivityNavigation = dbActivity;
            dbTime.TicketNumberNavigation = dbTicketNumber;
            dbTime.DescriptionNavigation = dbTaskDescription;
        }

        _dbContext.SaveChanges();
    }
}
