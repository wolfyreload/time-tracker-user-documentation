// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace TaskTracker.Business.Model.CaptureView;

public class ScreenshotModel
{
    public byte[] ScreenshotData { get; init; } = null!;
    public string ScreenshotName { get; init; } = null!;
}
