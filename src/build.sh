#!/bin/bash

BuildStartTime="$(date +%s)"

gitVersion=$(git describe --tags)
gitVersion="${gitVersion//[$'\r\n']}"

# Cleanup
rm -R ./Staging
rm -R ./Release
rm ./deb/time-tracker.deb
rm -r ./deb/time-tracker/opt

# Make directories needed for the build
mkdir -p ./Assets
mkdir -p ./deb/time-tracker/DEBIAN/
mkdir -p ./deb/time-tracker/opt/TimeTracker/

set -e

obfuscate () {
  path=$1
  pushd "${path}" || exit
  dotnet dotnet obfuscar.console ../../../obfuscar.xml
  mv ./Obfuscated/*.dll ./
  rm -r Obfuscated
  popd || exit
}

build_api () {
  pushd ./TaskTracker.API/ || exit
  dotnet tool restore
  dotnet clean --verbosity quiet
  dotnet restore --verbosity quiet
  echo "Creating normal version of backend that needs .net 8 installed"
  dotnet publish \
    --configuration Release \
    --output ../Release/Linux/App \
    --runtime linux-x64 \
    --self-contained \
    --verbosity quiet \
    /property:DebugType=None \
    /property:DebugSymbols=False
  dotnet publish \
    --configuration Release \
    --output ../Release/Windows/App \
    --runtime win-x64 \
    --self-contained \
    --verbosity quiet \
    /property:DebugType=None \
    /property:DebugSymbols=False
  cp ../README-Linux.md ../Release/Linux/README.md
  cp ../README-Windows.md ../Release/Windows/README.txt
  chmod +x ../Release/Linux/App/TimeTrackerService
  
  # obfuscation
  obfuscate "../Release/Windows/App" 
  obfuscate "../Release/Linux/App"
  
  # startup scripts
  cp ../TimeTrackerService.sh ../Release/Linux/
  chmod +x ../Release/Linux/TimeTrackerService.sh
  cp ../TimeTrackerService.bat ../Release/Windows/
  
  popd || exit
}

build_frontend () {
  echo "Building frontend"
  pushd ./TaskTracker.UI || exit
  pnpm i
  npm run build:prod
  cp -R ./dist/browser/* ../Release/Windows/App/ClientApp/
  cp -R ./dist/browser/* ../Release/Linux/App/ClientApp/
  popd || exit
}

write_version () {
  echo "${gitVersion}" > ./Release/Linux/App/ClientApp/assets/version.txt
  echo "${gitVersion}" > ./Release/Windows/App/ClientApp/assets/version.txt
}

make_linux_zip () {
  echo "make service executable and copy platform dependant README files"
  pushd ./Release/Linux/ || exit
  tar -czf ../../Assets/TimeTracker.Linux."${gitVersion}".tar.gz *
  popd || exit
}

make_windows_zip () {
  echo "zipping assets for deployment"
  pushd ./Release/Windows/ || exit
  zip -9 -r -q ../../Assets/TimeTracker.Windows."${gitVersion}".zip *
  popd || exit
}

make_deb () {
    echo "making deb file"
    cp deb-control-source ./deb/time-tracker/DEBIAN/control -f
    sed -i "s|##versionNumber##|${gitVersion}|" ./deb/time-tracker/DEBIAN/control
    cp -r ./Release/Linux/* ./deb/time-tracker/opt/TimeTracker/
    pushd deb || exit
    dpkg-deb --build --root-owner-group time-tracker
    cp time-tracker.deb ../Assets/time-tracker-"${gitVersion}".deb
    popd || exit
}

build_api
build_frontend
write_version
make_linux_zip
make_windows_zip
make_deb

BuildDuration=$[ $(date +%s) - ${BuildStartTime} ]
echo Total build time: "${BuildDuration}" seconds