# Installation

To install and run Time Tracker on linux double click on the TimeTracker.deb file and install with Eddy.

Enable and start the service

```bash
systemctl --user daemon-reload
systemctl start --user time-tracker
systemctl enable --user time-tracker
```

navigate to <http://127.0.0.1:8093> in Chrome or Edge to use the application

# User files location

If you want to remove a screenshot with sensitive information all the screenshots are located at ~/.local/Share/TimeTracker/Screenshots
