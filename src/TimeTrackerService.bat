cd /D "%~dp0"

taskkill /im "TimeTrackerService.exe" /F

cd App
TimeTrackerService.exe --UpdateAutoStartShortcut