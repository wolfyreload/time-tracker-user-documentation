using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using Serilog;

namespace TaskTracker.Business.Helpers;

public static class AutoStartHelper
{
    public static void SetAutoStart(bool isAutoStartEnabled)
    {
        var startDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var shortcutFileContent =
                $@"
[Desktop Entry]
Type=Application
Exec={Directory.GetCurrentDirectory()}/TimeTrackerService --SkipLaunchBrowser
Hidden=false
NoDisplay=false
X-GNOME-Autostart-enabled=true
Name=Time Tracker Service
Comment=
            ";
            var shortcutFilePath = Path.Combine(
                startDirectory,
                $"{Environment.GetEnvironmentVariable("HOME")}/.config/autostart/time-tracker.desktop"
            );
            var fileInfo = new FileInfo(shortcutFilePath);
            switch (isAutoStartEnabled)
            {
                case true:
                    File.WriteAllText(shortcutFilePath, shortcutFileContent);
                    break;
                case false when fileInfo.Exists:
                    fileInfo.Delete();
                    break;
            }
        }
        else
        {
            var shortcutFilePath =
                $"{Environment.GetFolderPath(Environment.SpecialFolder.Startup)}/TimeTrackerService.lnk";
            var applicationPath = $"{Directory.GetCurrentDirectory()}/TimeTrackerService.exe";
            Log.Debug($"Shortcut file path:{shortcutFilePath}");
            Log.Debug($"Application path:{applicationPath}");
            var shortcutLink = (IShellLink)new ShellLink();
            shortcutLink.SetDescription("Task Tracker Service");
            shortcutLink.SetPath(applicationPath);
            shortcutLink.SetArguments("--SkipLaunchBrowser --HideConsoleWindow");
            var shortcutFile = (IPersistFile)shortcutLink;
            var fileInfo = new FileInfo(shortcutFilePath);
            switch (isAutoStartEnabled)
            {
                case true:
                    shortcutFile.Save(Path.Combine(shortcutFilePath, shortcutFilePath), false);
                    break;
                case false when fileInfo.Exists:
                    fileInfo.Delete();
                    break;
            }
        }
    }
}

// a bunch of nonsense I need to make shortcuts for windows....
[ComImport]
[Guid("00021401-0000-0000-C000-000000000046")]
internal class ShellLink { }

[ComImport]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("000214F9-0000-0000-C000-000000000046")]
internal interface IShellLink
{
    void GetPath(
        [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile,
        int cchMaxPath,
        out IntPtr pfd,
        int fFlags
    );
    void GetIDList(out IntPtr ppidl);
    void SetIDList(IntPtr pidl);
    void GetDescription(
        [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName,
        int cchMaxName
    );
    void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
    void GetWorkingDirectory(
        [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir,
        int cchMaxPath
    );
    void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
    void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cchMaxPath);
    void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
    void GetHotkey(out short pwHotkey);
    void SetHotkey(short wHotkey);
    void GetShowCmd(out int piShowCmd);
    void SetShowCmd(int iShowCmd);
    void GetIconLocation(
        [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath,
        int cchIconPath,
        out int piIcon
    );
    void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
    void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
    void Resolve(IntPtr hwnd, int fFlags);
    void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
}
