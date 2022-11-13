#!/bin/bash

killall -e "TimeTrackerService"
mkdir -p ~/Tools/TimeTracker
/bin/bash build.sh
rm -R ~/Tools/TimeTracker/ClientApp/*
cp -R ./Release/Linux/* ~/Tools/TimeTracker/
nohup ~/Tools/TimeTracker/TimeTrackerService &
