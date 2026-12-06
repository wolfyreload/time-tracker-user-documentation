using ClosedXML.Excel;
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
                CAST(SUM(TimeTakenInSeconds)/60 AS INTEGER) AS TimeTakenInMinutes
            FROM
            (
                SELECT c.ClientName,
                       p.ProjectName,
                       a.ActivityName,
                       tn.TicketNumber,
                       td.TaskDescription,
                       t.StartTime,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 * 60 AS INTEGER)+1 AS TimeTakenInSeconds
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
            var timeTakenInMinutesRoundUp = calculateRoundUpMinutes(item.TimeTakenInMinutes);

            var timeTakenRoundUpString = formatAsHoursString(timeTakenInMinutesRoundUp);
            var timeTakenString = formatAsHoursString(item.TimeTakenInMinutes);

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

    public TimeSummaryMonthItemModel GetTimeSummaryForMonth(DateTime startDate, DateTime endDate)
    {
        using var conn = new SqliteConnection(GlobalConfigurationSettings.ConnectionString);
        var query =
            @"
            SELECT
                a.ClientName,
                ProjectName,
                ActivityName,
                CAST(SUM(TimeTakenInSeconds)/60 AS INTEGER) AS TimeTakenInMinutes
            FROM
            (
                SELECT c.ClientName,
                       p.ProjectName,
                       a.ActivityName,
                       CAST((JulianDay(t.EndTime) - JulianDay(t.StartTime)) * 24 * 60 * 60 AS INTEGER)+1 AS TimeTakenInSeconds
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

        var returnList = new List<TimeSummaryMonthListModel>();
        foreach (var item in list)
        {
            var timeTakenInMinutesRounded = calculateRoundUpMinutes(item.TimeTakenInMinutes);
            var timeTakenInHoursRoundedString = formatAsHoursString(timeTakenInMinutesRounded);
            var timeTakenString = formatAsHoursString(item.TimeTakenInMinutes);

            var returnItem = new TimeSummaryMonthListModel()
            {
                ClientName = item.ClientName,
                ProjectName = item.ProjectName,
                ActivityName = item.ActivityName,
                TimeTakenInHoursRoundedFormat = timeTakenInHoursRoundedString,
                TimeTakenInMinutesRounded = timeTakenInMinutesRounded,
                TimeTakenInHoursFormat = timeTakenString,
                TimeTakenInMinutes = item.TimeTakenInMinutes,
            };
            returnList.Add(returnItem);
        }

        var model = new TimeSummaryMonthItemModel() { ItemList = returnList };

        return model;
    }

    public byte[] ExportTimeSummaryForDayXlsx(DateTime date)
    {
        var summary = GetTimeSummaryForDay(date);
        return BuildDaySummaryWorkbook(summary.ItemList);
    }

    public byte[] ExportTimeSummaryForMonthXlsx(DateTime startDate, DateTime endDate)
    {
        var summary = GetTimeSummaryForMonth(startDate, endDate);
        return BuildMonthSummaryWorkbook(summary.ItemList);
    }

    internal static byte[] BuildDaySummaryWorkbook(IReadOnlyList<TimeSummaryListModel> items)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Day Summary");

        var headers = new[]
        {
            "Start Time",
            "Client Name",
            "Project Name",
            "Activity Name",
            "Ticket Number",
            "Description",
            "Time Taken",
            "Rounded",
        };

        for (var col = 0; col < headers.Length; col++)
        {
            worksheet.Cell(1, col + 1).Value = headers[col];
        }

        worksheet.Row(1).Style.Font.Bold = true;

        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var row = i + 2;
            worksheet.Cell(row, 1).Value = item.StartTime;
            worksheet.Cell(row, 2).Value = item.ClientName;
            worksheet.Cell(row, 3).Value = item.ProjectName;
            worksheet.Cell(row, 4).Value = item.ActivityName;
            worksheet.Cell(row, 5).Value = item.TicketNumber;
            worksheet.Cell(row, 6).Value = item.TaskDescription;
            worksheet.Cell(row, 7).Value = item.TimeTakenInHoursFormat;
            worksheet.Cell(row, 8).Value = item.TimeTakenInHoursRoundedFormat;
        }

        var totalRow = items.Count + 2;
        var totalMinutes = items.Sum(x => x.TimeTakenInMinutes);
        var totalMinutesRounded = items.Sum(x => x.TimeTakenInMinutesRounded);
        worksheet.Cell(totalRow, 6).Value = "Total Hours";
        worksheet.Cell(totalRow, 6).Style.Font.Bold = true;
        worksheet.Cell(totalRow, 7).Value = formatAsHoursString(totalMinutes);
        worksheet.Cell(totalRow, 8).Value = formatAsHoursString(totalMinutesRounded);

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    internal static byte[] BuildMonthSummaryWorkbook(IReadOnlyList<TimeSummaryMonthListModel> items)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Month Summary");

        var headers = new[]
        {
            "Client Name",
            "Project Name",
            "Activity Name",
            "Time Taken",
            "Rounded",
        };

        for (var col = 0; col < headers.Length; col++)
        {
            worksheet.Cell(1, col + 1).Value = headers[col];
        }

        worksheet.Row(1).Style.Font.Bold = true;

        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var row = i + 2;
            worksheet.Cell(row, 1).Value = item.ClientName;
            worksheet.Cell(row, 2).Value = item.ProjectName;
            worksheet.Cell(row, 3).Value = item.ActivityName;
            worksheet.Cell(row, 4).Value = item.TimeTakenInHoursFormat;
            worksheet.Cell(row, 5).Value = item.TimeTakenInHoursRoundedFormat;
        }

        var totalRow = items.Count + 2;
        var totalMinutes = items.Sum(x => x.TimeTakenInMinutes);
        var totalMinutesRounded = items.Sum(x => x.TimeTakenInMinutesRounded);
        worksheet.Cell(totalRow, 3).Value = "Total Hours";
        worksheet.Cell(totalRow, 3).Style.Font.Bold = true;
        worksheet.Cell(totalRow, 4).Value = formatAsHoursString(totalMinutes);
        worksheet.Cell(totalRow, 5).Value = formatAsHoursString(totalMinutesRounded);

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static int calculateRoundUpMinutes(int timeTakenInMinutes)
    {
        // Here we want to always have the data rounded off but we still want to bill for
        // something that took 5 minutes to do. So we increase the amount of captured minutes by 10
        // to ensure that we rounding up correctly. Same applies for if we do 50 minutes of work
        // it needs to get rounded up to 1 hour rather than being rounded down to 45 minutes
        return (timeTakenInMinutes + GlobalConfigurationSettings.RoundUpMinutes)
            / GlobalConfigurationSettings.RoundByMinutes
            * GlobalConfigurationSettings.RoundByMinutes;
    }

    private static string formatAsHoursString(int timeTakenInMinutesRoundUp)
    {
        var hoursPart = (timeTakenInMinutesRoundUp / 60).ToString().PadLeft(2, '0');
        var minutesPart = (timeTakenInMinutesRoundUp % 60).ToString().PadLeft(2, '0');
        var timeTakenInHoursRoundUpString = $"{hoursPart}:{minutesPart}";
        return timeTakenInHoursRoundUpString;
    }
}
