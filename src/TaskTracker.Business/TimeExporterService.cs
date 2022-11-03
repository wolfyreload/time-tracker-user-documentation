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
                       td.TaskDescription,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 AS INTEGER) AS TimeTakenInMinutes
                FROM TimeCapture t
                INNER JOIN Activity a ON t.ActivityID = a.ActivityID
                INNER JOIN Project p ON a.ProjectID = p.ProjectID
                INNER JOIN Client c ON p.ClientID = c.ClientID
                INNER JOIN TaskDescription td ON td.DescriptionID = t.DescriptionID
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

        long totalMinutes = 0;
        foreach (var item in list)
        {
            // Here we want to always have the data rounded off but we still want to bill for
            // something that took 5 minutes to do. So we increase the amount of captured minutes by 10
            // to ensure that we rounding up correctly. Same applies for if we do 50 minutes of work
            // it needs to get rounded up to 1 hour rather than being rounded down to 45 minutes
            item.TimeTakenInMinutes = (item.TimeTakenInMinutes + 10) / 15 * 15;
            totalMinutes += item.TimeTakenInMinutes;

            var hoursPart = (item.TimeTakenInMinutes / 60).ToString().PadLeft(2, '0');
            var minutesPart = (item.TimeTakenInMinutes % 60).ToString().PadLeft(2, '0');
            item.TimeTakenInHoursFormat = $"{hoursPart}:{minutesPart}";
        }

        var hoursPartTotal = (totalMinutes / 60).ToString().PadLeft(2, '0');
        var minutesPartTotal = (totalMinutes % 60).ToString().PadLeft(2, '0');
        list.Add(
            new TimeExporterListModel()
            {
                TaskDescription = "Total",
                TimeTakenInHoursFormat = $"{hoursPartTotal}:{minutesPartTotal}"
            }
        );

        return list;
    }
}
