; TimeTracker Installer

[Setup]
ArchitecturesInstallIn64BitMode=x64
AppName=Time Tracker
AppVersion=##versionNumber##
WizardStyle=modern
DefaultDirName={autopf}\TimeTracker
OutputBaseFilename=TimeTracker.Installer.{#SetupSetting("AppVersion")}
Compression=lzma2
SolidCompression=yes

[Files]
Source: ".\Staging\*"; DestDir: "{app}" ; Flags: ignoreversion recursesubdirs

[Run]
Filename: "{cmd}"; Parameters: "/C ""explorer.exe http://127.0.0.1:8093"" "
Filename: "{app}\TimeTrackerService.exe"; Description: "Launch application"; Flags: postinstall nowait

[icons]
Name: "{commonstartup}\TimeTracker"; Filename: "{app}\TimeTrackerService.exe"

[UninstallRun]
Filename: "{cmd}"; Parameters: "/C ""taskkill /im TimeTrackerService.exe /f"" " ; RunOnceId: "DelService"