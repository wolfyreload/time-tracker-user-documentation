using System.Drawing;

namespace TaskTracker.Business.Model;

public class WindowInformationModel
{
    public string WindowTitle { get; init; } = null!;
    public string ApplicationPath { get; init; } = null!;
    public byte[]? Screenshot { get; init; }

    public override string ToString()
    {
        return $"Window Title: {WindowTitle}\nApplicationPath:{ApplicationPath}";
    }

    public override bool Equals(object? other)
    {
        var model = other as WindowInformationModel;
        if (model == null)
            return false;
        return ApplicationPath == model.ApplicationPath;
    }

    public override int GetHashCode()
    {
        return ApplicationPath.GetHashCode();
    }
}
