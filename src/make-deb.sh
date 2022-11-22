#!/bin/bash

rm ./deb/time-tracker.deb
rm -r ./deb/time-tracker/opt

set -e

# /bin/bash build.sh

mkdir -p ./deb/time-tracker/opt/TimeTracker/
cp -r ./Release/Linux/* ./deb/time-tracker/opt/TimeTracker/
pushd deb || exit
dpkg-deb --build --root-owner-group time-tracker
gitVersion=$(git describe --tags)
mv time-tracker.deb ../Assets/time-tracker-"${gitVersion}".deb
popd || exit

# need to run the following to enable and start the service
# systemctl --user daemon-reload
# systemctl --user enable time-tracker.service 
# systemctl --user start time-tracker.service