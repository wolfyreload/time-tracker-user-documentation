using System.Drawing;

namespace TaskTracker.Business.Model;

public class WindowInformationModel
{
    public string WindowTitle { get; set; }
    public string ApplicationPath { get; set; }
    public Bitmap? Screenshot { get; set; }

    public override string ToString()
    {
        return $"Window Title: {WindowTitle}\nApplicationPath:{ApplicationPath}";
    }

    public override bool Equals(object? other)
    {
        if (other is not WindowInformationModel) return false;
        return WindowTitle == ((WindowInformationModel)other).WindowTitle;
    }

    public override int GetHashCode()
    {
        return WindowTitle.GetHashCode();
    }
}