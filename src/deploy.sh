#!/bin/bash

taskkill //im "TaskTracker.API.exe" //F
/bin/bash build.sh
rm -R ../../../Tools/TaskTracker/ClientApp/*
cp -R ./Release/* ../../../Tools/TaskTracker/
../../../Tools/TaskTracker/TaskTracker.API.exe &
