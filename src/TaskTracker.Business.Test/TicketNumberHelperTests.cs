using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Test;

public class TicketNumberHelperTests
{
    [Test]
    public void TicketWithNoExtraData()
    {
        var processedTicketNumber = TicketNumberHelper.ProcessTicketNumber("PROJECT-1");
        Assert.That("PROJECT-1", Is.EqualTo(processedTicketNumber));
    }

    [Test]
    public void TicketWithExtraData()
    {
        var processedTicketNumber = TicketNumberHelper.ProcessTicketNumber(
            "PROJECT-1 This is the ticket summary"
        );
        Assert.That("PROJECT-1", Is.EqualTo(processedTicketNumber));
    }
}
