using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Test;

public class TicketNumberHelperTests
{
    [Test]
    public void TicketWithNoExtraData()
    {
        var processedTicketNumber = TicketNumberHelper.ProcessTicketNumber("PROJECT-1");
        Assert.That(processedTicketNumber, Is.EqualTo("PROJECT-1"));
    }

    [Test]
    public void TicketWithExtraData()
    {
        var processedTicketNumber = TicketNumberHelper.ProcessTicketNumber(
            "PROJECT-1 This is the ticket summary"
        );
        Assert.That(processedTicketNumber, Is.EqualTo("PROJECT-1"));
    }
}
