namespace TaskTracker.Business.Helpers;

public static class TicketNumberHelper
{
    public static string ProcessTicketNumber(string ticketNumber)
    {
        ticketNumber ??= "";
        ticketNumber = ticketNumber.Replace("\r", " ");
        ticketNumber = ticketNumber.Replace("\n", " ");
        ticketNumber = ticketNumber.Replace("\t", " ");
        ticketNumber = ticketNumber.Trim();
        ticketNumber = ticketNumber.Split()[0];
        
        return ticketNumber;
    }
}