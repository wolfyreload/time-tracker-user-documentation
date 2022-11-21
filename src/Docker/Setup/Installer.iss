; TimeTracker Installer

[Setup]
ArchitecturesInstallIn64BitMode=x64
AppName=Time Tracker
AppVersion=##versionNumber##
WizardStyle=modern
DefaultDirName={autopf}\TimeTracker
DefaultGroupName=TimeTracker
OutputBaseFilename=TimeTracker.Installer.{#SetupSetting("AppVersion")}
Compression=lzma2
SolidCompression=yes

[Files]
Source: ".\Staging\*"; DestDir: "{app}" ; Flags: ignoreversion recursesubdirs

[Run]
Filename: "{app}\TimeTrackerService.exe"; Description: "Launch backend"; Flags: postinstall nowait
Filename: "{cmd}"; Parameters: "/C ""explorer.exe http://127.0.0.1:8093"" "; Description: "Launch frontend"; Flags: postinstall nowait

[icons]
Name: "{commonstartup}\Time Tracker Backend"; Filename: "{app}\TimeTrackerService.exe"
Name: "{group}\Time Tracker"; Filename: "{cmd}"; Parameters: "/C ""explorer.exe http://127.0.0.1:8093"" "

[UninstallRun]
Filename: "{cmd}"; Parameters: "/C ""taskkill /im TimeTrackerService.exe /f"" " ; RunOnceId: "DelService"