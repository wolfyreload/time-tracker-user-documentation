cd /D "%~dp0"

taskkill /im "TaskTrackerService.exe" /F

cd App
TimeTrackerService.exe --UpdateAutoStartShortcut