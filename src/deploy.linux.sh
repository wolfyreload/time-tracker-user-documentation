#!/bin/bash

killall -e "TaskTracker.API"
/bin/bash build.sh
rm -R ~/Tools/TaskTracker/ClientApp/*
cp -R ./Release/Linux/* ~/Tools/TaskTracker/
chmod +x ~/Tools/TaskTracker/TaskTracker.API 
nohup ~/Tools/TaskTracker/TaskTracker.API &
