using System.Drawing;

namespace TaskTracker.Business.Model;

public class WindowInformationModel
{
    public string WindowTitle { get; internal set; } = null!;
    public string ApplicationPath { get; internal set; } = null!;
    public byte[]? Screenshot { get; internal set; }

    public override string ToString()
    {
        return $"Window Title: {WindowTitle}\nApplicationPath:{ApplicationPath}";
    }

    public override bool Equals(object? other)
    {
        var model = other as WindowInformationModel;
        if (model == null)
            return false;
        return WindowTitle == model.WindowTitle;
    }

    public override int GetHashCode()
    {
        return ApplicationPath.GetHashCode();
    }
}
