using ClosedXML.Excel;
using TaskTracker.Business;
using TaskTracker.Business.Model.TimeSummary;

namespace TaskTracker.Business.Test;

public class TimeSummaryExportTests
{
    [Test]
    public void BuildDaySummaryWorkbook_WritesRowsAndTotals()
    {
        var items = new List<TimeSummaryListModel>
        {
            new()
            {
                StartTime = "09:00",
                ClientName = "Acme",
                ProjectName = "Website",
                ActivityName = "Dev",
                TicketNumber = "ACME-1",
                TaskDescription = "Feature work",
                TimeTakenInMinutes = 90,
                TimeTakenInHoursFormat = "01:30",
                TimeTakenInMinutesRounded = 105,
                TimeTakenInHoursRoundedFormat = "01:45",
            },
            new()
            {
                StartTime = "13:00",
                ClientName = "Acme",
                ProjectName = "Website",
                ActivityName = "Review",
                TicketNumber = "ACME-2",
                TaskDescription = "PR review",
                TimeTakenInMinutes = 30,
                TimeTakenInHoursFormat = "00:30",
                TimeTakenInMinutesRounded = 45,
                TimeTakenInHoursRoundedFormat = "00:45",
            },
        };

        var bytes = TimeSummaryService.BuildDaySummaryWorkbook(items);

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet("Day Summary");

        Assert.That(worksheet.Cell(1, 1).GetString(), Is.EqualTo("Start Time"));
        Assert.That(worksheet.Cell(2, 2).GetString(), Is.EqualTo("Acme"));
        Assert.That(worksheet.Cell(2, 7).GetString(), Is.EqualTo("01:30"));
        Assert.That(worksheet.Cell(3, 5).GetString(), Is.EqualTo("ACME-2"));
        Assert.That(worksheet.Cell(4, 6).GetString(), Is.EqualTo("Total Hours"));
        Assert.That(worksheet.Cell(4, 7).GetString(), Is.EqualTo("02:00"));
        Assert.That(worksheet.Cell(4, 8).GetString(), Is.EqualTo("02:30"));
    }

    [Test]
    public void BuildMonthSummaryWorkbook_WritesRowsAndTotals()
    {
        var items = new List<TimeSummaryMonthListModel>
        {
            new()
            {
                ClientName = "Acme",
                ProjectName = "Website",
                ActivityName = "Dev",
                TimeTakenInMinutes = 120,
                TimeTakenInHoursFormat = "02:00",
                TimeTakenInMinutesRounded = 120,
                TimeTakenInHoursRoundedFormat = "02:00",
            },
        };

        var bytes = TimeSummaryService.BuildMonthSummaryWorkbook(items);

        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet("Month Summary");

        Assert.That(worksheet.Cell(1, 1).GetString(), Is.EqualTo("Client Name"));
        Assert.That(worksheet.Cell(2, 3).GetString(), Is.EqualTo("Dev"));
        Assert.That(worksheet.Cell(3, 3).GetString(), Is.EqualTo("Total Hours"));
        Assert.That(worksheet.Cell(3, 4).GetString(), Is.EqualTo("02:00"));
        Assert.That(worksheet.Cell(3, 5).GetString(), Is.EqualTo("02:00"));
    }
}
