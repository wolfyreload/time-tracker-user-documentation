#!/bin/bash

taskkill //im "TaskTracker.API.exe" //F
/bin/bash build.sh
rm -R ../../../Tools/TaskTracker/ClientApp/*
cp -R ./Release/Linux/* ../../../Tools/TaskTracker/
dotnet ../../../Tools/TaskTracker/TaskTracker.API.dll &
