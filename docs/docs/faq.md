## Where is Time Tracker's data stored on my machine?

Navigate to C:\Users\fill-in-your-user-name-here\AppData\Local\TimeTracker in
File Explorer

![](img/faq/application-data-location.png)

-   **logs** - the application error logs used for diagnosing issues
-   **Screenshots** - folder has the screenshots taken by the application
    divided by day.
-   **time-tracker.db** - the SQLLite database storing all previously tracked
    time

!!! Tip

    Clean out old screenshots from time to time as this folder can grow
    quite large

## How to I backup Time Tracker's data as I'm changing to a new PC

See the section where Time Tracker is storing its data. Copy or zip the contents
of the folder to your backup medium.

Then simply create the TimeTracker folder in the \*\*\AppData\Local\*\* folder
on your new computer and start Time Tracker

## I would like to Sync my Time Tracker data between multiple machines. How would I go about that?

Unfortunately Time Tracker does not have any networking capabilities at present.
If this is a very common requirement then I will consider building in this
functionality in future

## How to remove Time Tracker from my computer?

### If you used the installer

Open **Settings** > **Apps** > **Installed apps**, find **Time Tracker** and
select **Uninstall**. The uninstaller closes Time Tracker and removes the
application, its shortcuts and the auto start shortcut.

Your tracked time, settings and screenshots are kept unless you tick **Delete my
tracked time, settings and screenshots** in the uninstaller.

### If you used the .zip file

Find the Time Tracker tray icon

![](./img/tray-icon.png)

Right-click on the tray icon and select the **Exit** menu option

Next, we will remove the screenshots and database for the tool. In File
Explorer, navigate to C:
\Users\fill-in-your-user-name-here\AppData\Local\TimeTracker now delete the
contents of this folder

![application-data-location](img/faq/application-data-location.png)

Finally, remove the zip file and the files you have extracted.

Time Tracker will now be completely uninstalled from your computer.
