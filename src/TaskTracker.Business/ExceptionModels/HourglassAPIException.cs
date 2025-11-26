namespace TaskTracker.Business.ExceptionModels;

public class HourglassApiException(string message) : Exception(message);
