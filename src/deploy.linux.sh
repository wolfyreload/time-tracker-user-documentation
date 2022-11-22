#!/bin/bash

/bin/bash build.sh

# uninstall deb 
sudo apt-get -y remove time-tracker

# install new deb
sudo apt-get -y install ./deb/time-tracker.deb

nohup /opt/TimeTracker/TimeTrackerService &
