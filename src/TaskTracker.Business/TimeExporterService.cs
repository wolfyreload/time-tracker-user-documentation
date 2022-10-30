using Dapper;
using Microsoft.Data.Sqlite;
using TaskTracker.Business.Model.TimeExporter;

namespace TaskTracker.Business;

public class TimeExporterService
{
    public List<TimeExporterListModel> GetTimeExportList(DateTime startDate)
    {
        var endDate = startDate.AddDays(1);
        using var conn = new SqliteConnection(GlobalConfigurationSettings.ConnectionString);
        var query =
            @"
            SELECT
                a.ClientName,
                ProjectName,
                ActivityName,
                TicketNumber,
                TaskDescription,
                SUM(TimeTakenInMinutes) AS TimeTakenInMinutes
            FROM
            (
                SELECT c.ClientName,
                       p.ProjectName,
                       a.ActivityName,
                       t.TicketNumber,
                       t.TaskDescription,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 AS INTEGER) AS TimeTakenInMinutes
                FROM TimeCapture t
                INNER JOIN Activity a ON t.ActivityID = a.ActivityID
                INNER JOIN Project p ON a.ProjectID = p.ProjectID
                INNER JOIN Client c ON p.ClientID = c.ClientID
                WHERE t.ActivityID IS NOT NULL
                  AND a.ActivityName <> ''
                  AND t.StartTime BETWEEN @StartDate AND @EndDate
            ) as a
            GROUP BY ClientName, ProjectName, ActivityName, TicketNumber, TaskDescription
            ORDER BY ClientName, ProjectName, ActivityName, TicketNumber, TaskDescription;
        ";
        var list = conn.Query<TimeExporterListModel>(
                query,
                new { StartDate = startDate, EndDate = endDate }
            )
            .ToList();

        foreach (var item in list)
        {
            var hoursPart = (item.TimeTakenInMinutes / 60).ToString().PadLeft(2, '0');
            var minutesPart = (item.TimeTakenInMinutes % 60).ToString().PadLeft(2, '0');
            item.TimeTakenInHoursFormat = $"{hoursPart}:{minutesPart}";
        }

        return list;
    }
}
