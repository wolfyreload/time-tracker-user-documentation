# Release Notes

Highlights of the most recent Time Tracker versions. Versions marked
**upcoming** are still in development and haven't been released yet.

## 1.9.4 (2026-12-09)

**Improvements**

-   New Windows installer that adds Start Menu and Desktop shortcuts and an
    uninstaller, without needing administrator rights
-   Time Tracker opens its own capture window on start up instead of a web
    browser
-   Only one copy of Time Tracker runs at a time. Launching it again opens the
    capture window of the copy that is already running
-   Updated the README files included with the Windows and Linux downloads
-   New theme selector to choose the application's look
-   Clearer markers when selecting an activity range on the capture screen
-   Updated documentation screenshots

**Fixes**

-   Opening the capture window no longer crashes Time Tracker on Windows when it
    is installed
-   The capture window shows the Time Tracker icon in the Windows taskbar
-   Reuse chips are coloured correctly in dark mode
-   Scrollbars work again on the recent captures list
-   The capture screen no longer refreshes while you are drag-selecting a range
-   A blank description is allowed when allocating time

## 1.9.2 (2026-12-06)

**Improvements**

-   Export XLSX files from the summary screens
-   The time capture window opens maximized
-   The Captured bar shows the ticket number, client name and duration
-   New Selected duration field on the capture screen

## 1.9.1 (2026-12-02)

**Improvements**

-   Close button on the preview window
-   The scrollbar on the Activity/Captured section sits lower

## 1.9.0 (2026-11-28)

**Improvements**

-   The Start and End bars are combined into a single Activity bar, and you can
    drag and drop to select an activity range
-   The preview moved to a floating panel that appears on hover
-   Timeline colour legend with clearer colours, plus selection guidance and a
    warning when clicking on already captured time
-   Recently used entries are shown as reuse cards instead of a table, and the
    top menu is cleaner
-   The bulk allocation screen now matches the main capture screen
-   Beta end date extended to 2027-03-31

**Fixes**

-   The preview grid no longer blocks the Clear and Allocate Time buttons
-   Linux opens the application in the default browser again

## 1.8.2 (2026-10-03)

**Improvements**

-   Capture time inside the application's own window instead of a web browser

## 1.8.0 (2026-08-18)

**Improvements**

-   New UI component library and framework updates, with a refreshed look

## 1.7.9 (2026-07-07)

**Improvements**

-   New **Today** button on the capture screen
-   Summary of unallocated time on the capture screen
-   Search in the capture view finds matches more easily
-   Beta end date extended to 2026-10-31

**Fixes**

-   Activity dropdown filtering in the capture form
-   Support for X11 on Linux
-   Security patch for the bundled SQLite library
