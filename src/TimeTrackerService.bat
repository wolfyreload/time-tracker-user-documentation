cd /D "%~dp0"

taskkill /im "TimeTrackerService.exe" /F

cd App
START TimeTrackerService.exe --UpdateAutoStartShortcut --SkipLaunchBrowser