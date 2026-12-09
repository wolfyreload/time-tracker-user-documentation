# Time Tracker

Time Tracker is a .NET 10 backend (ASP.NET Core API with an Avalonia tray icon and capture window) and an Angular
frontend in `TaskTracker.UI`. The user documentation lives in the `docs` folder and is published to
<https://wolfyreload.github.io/time-tracker-user-documentation/>.

## Prerequisites

* Install [mise](https://mise.jdx.dev/). Running `mise install` in the repository installs the .NET SDK, Node.js,
  Python and PowerShell versions the project uses (see `mise.toml`)
* To build release packages on Linux you also need NSIS, zip and dpkg-deb:
  ```sudo apt install nsis zip dpkg```

## Development

Run these commands from the repository root:

| Command             | What it does                                                             |
|---------------------|--------------------------------------------------------------------------|
| `mise run dev`      | Starts the backend and frontend development servers together             |
| `mise run backend`  | Starts the backend on <http://localhost:5000> in portable mode           |
| `mise run frontend` | Starts the Angular development server on <http://localhost:4200>         |
| `mise run build`    | Builds the backend and frontend                                          |
| `mise run test`     | Runs the .NET tests                                                      |
| `mise run format`   | Formats the C#, TypeScript and Markdown files                            |
| `mise run docs`     | Serves the user documentation locally                                    |

In development the backend runs with `--Portable`, so the database, logs and screenshots are stored next to the
build output instead of in your user profile.

## Building release packages

Run ```mise run publish```. It builds the frontend, publishes a self-contained backend for `linux-x64` and `win-x64`,
obfuscates the assemblies and writes the following to the **Assets** folder:

* **TimeTracker.Windows.x.y.z.Setup.exe** - the Windows installer (built with NSIS from `installer/TimeTracker.nsi`)
* **TimeTracker.Windows.x.y.z.zip** - the portable Windows build
* **TimeTracker.Linux.x.y.z.tar.gz** - the portable Linux build
* **time-tracker-x.y.z.deb** - the Debian package

The version number comes from `git describe --tags`. The unpacked builds are left in **Release/Windows** and
**Release/Linux**, and `README-Windows.md` and `README-Linux.md` are copied into them as the user-facing readme.

## Running the application

* Production builds serve the application on <http://127.0.0.1:8093>, open the capture window on start up and show a
  tray icon. Left-click the tray icon or choose **Capture Time** to open the capture window again
* Only one instance runs per user. Launching the application again opens the capture window of the running instance
* User data (database, logs and screenshots) is stored in `%LOCALAPPDATA%\TimeTracker` on Windows and
  `~/.local/share/TimeTracker` on Linux, unless the application is started with `--Portable`
* Auto start can be turned on in **Global Settings**. On Windows this adds a shortcut to the Startup folder and on
  Linux it adds `~/.config/autostart/time-tracker.desktop`

Command line options for `TimeTrackerService`:

| Option                      | Effect                                                                    |
|-----------------------------|---------------------------------------------------------------------------|
| `--Portable`                | Stores user data next to the application instead of in the user profile  |
| `--SkipLaunchBrowser`       | Doesn't open the capture window on start up (used by auto start)         |
| `--UpdateAutoStartShortcut` | Refreshes the auto start shortcut if auto start is enabled                |
