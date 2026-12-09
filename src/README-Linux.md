# Time Tracker for Linux

The full documentation is available at <https://wolfyreload.github.io/time-tracker-user-documentation/>.

## Installation

Install the **time-tracker-x.y.z.deb** package by double-clicking it, or from a terminal:

```sudo apt install ./time-tracker-x.y.z.deb```

This installs Time Tracker to `/opt/TimeTracker` along with the tools it needs (`scrot`, `xdotool` and `xprintidle`).
On KDE Wayland, Time Tracker uses `spectacle` to take screenshots instead.

If you're using the **TimeTracker.Linux.x.y.z.tar.gz** archive instead, extract it anywhere and run
`TimeTrackerService.sh`.

## Using Time Tracker

Start the application by launching **Time Tracker Background Service** from your application menu. A Time Tracker icon
appears in the system tray:

* Left-click the tray icon, or right-click it and choose **Capture Time**, to open the capture screen
* You can also open <http://127.0.0.1:8093> in your browser

Only one copy of Time Tracker runs at a time. Launching it again opens the capture screen of the copy that is already
running.

To start Time Tracker automatically when you log in, open **Global Settings**, set **Auto Start Application** to
enabled and click **Save**.

## User files location

Your tracked time, settings, logs and screenshots are stored in `~/.local/share/TimeTracker`. If you want to remove a
screenshot with sensitive information, the screenshots are in the `Screenshots` folder there.
