namespace TaskTracker.Business.Model;

public class BetaExpiredException : Exception
{
    public BetaExpiredException()
        : base("Application Beta expired") { }
}
