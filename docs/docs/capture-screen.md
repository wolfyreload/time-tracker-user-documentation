## Introduction

**Time Tracker** tracks the duration of the currently focused window title and
application path. Every time you focus on a new window, Time Tracker takes a
screenshot and captures the new window title and application path.

After using the tool for a few hours, it's easy to find out what you've been
doing all day.

![](img/capture-screen/application-overview.png)

To track time, hover over the **Activity** row until you find where the work
started and click that block. Then click the block where the activity ended—or
drag across blocks to select the whole range in one gesture. The selected span
is highlighted on the Activity row. On-screen guidance under the timelines tells
you the next step until both ends of the range are selected.

A color legend above the timelines explains block colors (activity, idle,
allocated, selected, search matches, and so on).

![](img/capture-screen/application-overview-start-and-end.png)

!!! Tip

    Use the screenshots to see what you have done. Hovering a timeline block shows a
    floating preview; once you select a range, the Start and End screenshots stay
    visible underneath while you continue hovering. Use **Show segments** to expand
    the detailed list of windows in that range.

Now that you have selected the start and end time for the activity, either click
the **Allocate Time** button or select any area in the Capture line. If you
click the Capture line before selecting a start and end, a short warning reminds
you to finish the range first.

![](img/capture-screen/application-overview-capture-line.png)

Fill in what you did during this period. In my case, I worked on the
documentation for this tool. On the left, **Reuse recent** cards show client,
project, activity, ticket, and a short description—click one to fill the form on
the right. Use the filter box to narrow the list. Client, Project, Activity, and
Description are required; **Save** stays disabled until those fields are filled.

![](img/capture-screen/capture-time.png)

When you are finished, click the **Save** button.

Now that you have allocated your time, it will appear in blue on the capture
line.

![](img/capture-screen/show-captured-time.png)

!!! Tip

    You can record additional time to any time you have previously recorded by
    selecting a new range on the **Activity** row and then selecting the blue capture line
    of an existing client/project/activity.

!!! Tip

    You can search for any part of the application path, window title, client name, project name
    or activity name using the global search box in the top right-hand corner. Matches are
    outlined so their original colors stay visible. On the Activity row, Idle and No activity
    use muted colors so allocated and unallocated blocks stay easier to read.

When you are done for the day you can easily see what activities you have spent
your day on by simply clicking on the [Summary](summary.md) button.

You can adjust the application settings by selecting the Settings >>
[Global Settings](global-settings.md) button.

Sometimes you may have some items you want to captur, such as a password
spreadsheet, or a sensitive email. To exclude screenshots for specific
applications or windows simply add an exclusion by clicking on the Settings >>
[Exclusions](exclusions.md) button.

Do you have daily repetitive tasks such as answering emails, checking on ticket
statuses etc? To simplify this process you can set up automatic tagging by using
the Settings >> [Auto Capture](auto-capture.md) button.
