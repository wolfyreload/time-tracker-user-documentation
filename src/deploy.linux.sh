#!/bin/bash

# stop script on failure
set -e

/bin/bash build.sh

# ignore errors
set +e

# uninstall deb 
sudo apt-get -y remove time-tracker
killall -e "TimeTrackerService"

# install new deb
sudo apt-get -y install ./deb/time-tracker.deb

nohup /opt/TimeTracker/App/TimeTrackerService &
