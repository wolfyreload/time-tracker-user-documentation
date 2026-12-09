# Build Instructions

* Install the dotnet 6 SDK
* Install NSIS to build the Windows installer: ```sudo apt install nsis```
* Build the application with ```mise run publish```. The Windows installer is written to
  **Assets/TimeTracker.Windows.x.y.z.Setup.exe** next to the .zip, .tar.gz and .deb packages

# Deployment Instructions

* Copy the build assets from the **Release** folder to anywhere on your computer
* Run the **TaskTracker.API.exe** file
* You might want the application to start up automatically with your computer, if so, copy a shortcut link of the
  executable to C:\Users\your-user-name\AppData\Roaming\Microsoft\Windows\Start Menu\Programs\Startup and the tool
  should start up with the computer
* Access the application via <http://localhost:8093>
* For the windows build run the following on windows ```dotnet publish --configuration Release --output ../Release/Windows/App --runtime win-x64 --self-contained  --verbosity quiet /property:DebugType=None /property:DebugSymbols=False``` and copy the TimeTrackerService.exe file over the one that is generated in linux as this stops the terminal window from opening