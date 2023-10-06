using Dapper;
using Microsoft.Data.Sqlite;
using TaskTracker.Business.Model.TimeSummary;

namespace TaskTracker.Business;

public class TimeSummaryService
{
    public TimeSummaryItemModel GetTimeSummaryForDay(DateTime startDate)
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
                MIN(StartTime) AS StartTime,
                SUM(TimeTakenInMinutes) AS TimeTakenInMinutes
            FROM
            (
                SELECT c.ClientName,
                       p.ProjectName,
                       a.ActivityName,
                       tn.TicketNumber,
                       td.TaskDescription,
                       t.StartTime,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 AS INTEGER) AS TimeTakenInMinutes
                FROM TimeCapture t
                INNER JOIN Activity a ON t.ActivityID = a.ActivityID
                INNER JOIN Project p ON a.ProjectID = p.ProjectID
                INNER JOIN Client c ON p.ClientID = c.ClientID
                INNER JOIN TaskDescription td ON td.DescriptionID = t.DescriptionID
                INNER JOIN TicketNumber tn ON tn.TicketNumberID = t.TicketNumberID
                WHERE t.ActivityID IS NOT NULL
                  AND a.ActivityName <> ''
                  AND t.StartTime BETWEEN @StartDate AND @EndDate
            ) as a
            GROUP BY ClientName, ProjectName, ActivityName, TicketNumber, TaskDescription
            ORDER BY StartTime;
        ";
        var list = conn.Query<TimeExporterInternalListModel>(
                query,
                new { StartDate = startDate, EndDate = endDate }
            )
            .ToList();

        var returnList = new List<TimeSummaryListModel>();
        foreach (var item in list)
        {
            // Here we want to always have the data rounded off but we still want to bill for
            // something that took 5 minutes to do. So we increase the amount of captured minutes by 10
            // to ensure that we rounding up correctly. Same applies for if we do 50 minutes of work
            // it needs to get rounded up to 1 hour rather than being rounded down to 45 minutes
            var timeTakenInMinutesRoundUp = (item.TimeTakenInMinutes + 10) / 15 * 15;

            var timeTakenRoundUpString = formatAsHoursMinutes(timeTakenInMinutesRoundUp);
            var timeTakenString = formatAsHoursMinutes(item.TimeTakenInMinutes);

            var returnItem = new TimeSummaryListModel()
            {
                ClientName = item.ClientName,
                ProjectName = item.ProjectName,
                ActivityName = item.ActivityName,
                TicketNumber = item.TicketNumber,
                TaskDescription = item.TaskDescription,
                StartTime = item.StartTime.ToString("HH:mm"),
                TimeTakenInHoursRoundedFormat = timeTakenRoundUpString,
                TimeTakenInMinutesRounded = timeTakenInMinutesRoundUp,
                TimeTakenInHoursFormat = timeTakenString,
                TimeTakenInMinutes = item.TimeTakenInMinutes,
            };
            returnList.Add(returnItem);
        }

        var model = new TimeSummaryItemModel() { ItemList = returnList };

        return model;
    }

    private static string formatAsHoursMinutes(int timeTakenInMinutesRoundUp)
    {
        var hoursPart = (timeTakenInMinutesRoundUp / 60).ToString().PadLeft(2, '0');
        var minutesPart = (timeTakenInMinutesRoundUp % 60).ToString().PadLeft(2, '0');
        var timeTakenInHoursRoundUpString = $"{hoursPart}:{minutesPart}";
        return timeTakenInHoursRoundUpString;
    }

    public TimeSummaryMonthItemModel GetTimeSummaryForMonth(DateTime startDate, DateTime endDate)
    {
        using var conn = new SqliteConnection(GlobalConfigurationSettings.ConnectionString);
        var query =
            @"
            SELECT
                a.ClientName,
                ProjectName,
                ActivityName,
                SUM(TimeTakenInMinutes) AS TimeTakenInMinutes
            FROM
            (
                SELECT c.ClientName,
                       p.ProjectName,
                       a.ActivityName,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 AS INTEGER) AS TimeTakenInMinutes
                FROM TimeCapture t
                INNER JOIN Activity a ON t.ActivityID = a.ActivityID
                INNER JOIN Project p ON a.ProjectID = p.ProjectID
                INNER JOIN Client c ON p.ClientID = c.ClientID
                INNER JOIN TaskDescription td ON td.DescriptionID = t.DescriptionID
                INNER JOIN TicketNumber tn ON tn.TicketNumberID = t.TicketNumberID
                WHERE t.ActivityID IS NOT NULL
                  AND a.ActivityName <> ''
                  AND t.StartTime BETWEEN @StartDate AND @EndDate
            ) as a
            GROUP BY ClientName, ProjectName, ActivityName
            ORDER BY TimeTakenInMinutes DESC;
        ";
        var list = conn.Query<TimeExporterMonthInternalListModel>(
                query,
                new { StartDate = startDate, EndDate = endDate }
            )
            .ToList();

        long totalMinutes = 0;
        var returnList = new List<TimeSummaryMonthListModel>();
        foreach (var item in list)
        {
            // Here we want to always have the data rounded off but we still want to bill for
            // something that took 5 minutes to do. So we increase the amount of captured minutes by 10
            // to ensure that we rounding up correctly. Same applies for if we do 50 minutes of work
            // it needs to get rounded up to 1 hour rather than being rounded down to 45 minutes
            var timeTakenInMinutesRounded = (item.TimeTakenInMinutes + 10) / 15 * 15;

            var hoursPart = (timeTakenInMinutesRounded / 60).ToString().PadLeft(2, '0');
            var minutesPart = (timeTakenInMinutesRounded % 60).ToString().PadLeft(2, '0');
            var timeTakenInHoursRoundedFormat = $"{hoursPart}:{minutesPart}";
            var timeTakenString = formatAsHoursMinutes(item.TimeTakenInMinutes);

            var returnItem = new TimeSummaryMonthListModel()
            {
                ClientName = item.ClientName,
                ProjectName = item.ProjectName,
                ActivityName = item.ActivityName,
                TimeTakenInHoursRoundedFormat = timeTakenInHoursRoundedFormat,
                TimeTakenInMinutesRounded = timeTakenInMinutesRounded,
                TimeTakenInHoursFormat = timeTakenString,
                TimeTakenInMinutes = item.TimeTakenInMinutes,
            };
            returnList.Add(returnItem);
        }

        var model = new TimeSummaryMonthItemModel() { ItemList = returnList, };

        return model;
    }
}
