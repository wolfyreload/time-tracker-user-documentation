# Installation

To install and run Time Tracker on linux you'll need to install a couple of command line tools on your system

```terminal
sudo apt update
sudo apt install -y xprintidle xdotool scrot
```

Extract the TimeTracker*.tar.gz anywhere you wish on your system

Open "Startup Applications" configuration tool and add a new entry. 

* **Name** - call the application TimeTracker
* **Command** - point the command to where you extracted the application, you need to point it to the TimeTrackerService executable. e.g. In my case I used ~/Tools/TimeTracker/TimeTrackerService

To run the application manually just execute the **TimeTrackerService** executable by double clicking on it (without having to restart your computer to test it).

To use the application open browser to <http://127.0.0.1:8093> in the browser of your choice. 

# Upgrading

Extract new version

Kill application **TimeTrackerService** in **Gnome System Monitor**

Copy the **time-tracker.db**, **time-tracker.db-shm**, **time-tracker.db-wal** files and the **screenshots** folder to folder with new version of application. 

# Removal

Remove entry in "Startup Applications" configuration tool for time tracker

Kill application **TimeTrackerService** in **Gnome System Monitor**

Delete the files that you extracted for the application

