#!/bin/bash

BuildStartTime="$(date +%s)"

# Cleanup
rm -R ./Staging
rm -R ./Release
rm -R ./Docker/Staging
rm ./deb/time-tracker.deb
rm -r ./deb/time-tracker/opt

# Make directories needed for the build
mkdir -p ./Assets
mkdir -p ./deb/time-tracker/DEBIAN/
mkdir -p ./Docker/Staging/
mkdir -p ./deb/time-tracker/opt/TimeTracker/

set -e

build_api () {
  pushd ./TaskTracker.API/ || exit
  dotnet clean --verbosity quiet
  echo "Creating self contained copy of the backend to obscure code"
  dotnet publish --configuration Release --output ../Staging --runtime win-x64 --self-contained --verbosity quiet
  echo "Creating normal version of backend that needs .net 6 installed"
  dotnet publish --configuration Release --output ../Release/Windows --runtime win-x64 --no-self-contained --verbosity quiet
  dotnet publish --configuration Release --output ../Release/Linux --runtime linux-x64 --self-contained --verbosity quiet
  popd
  
  echo "Obscuring C# code to avoid decompiling"
  dotnet tool run obfuscar.console obfuscar.xml -s
  cp ./Staging/temp/*.dll ./Release/Windows/ -f
  cp ./Staging/temp/*.dll ./Release/Linux/ -f
  rm -R ./Staging  
}

build_frontend () {
  echo "Building frontend"
  pushd ./TaskTracker.UI || exit
  git describe --tags > ./src/assets/version.txt
  sed -i 's/\r//' ./src/assets/version.txt
  sed -i 's/\n//' ./src/assets/version.txt
  pnpm i
  npm run build:prod
  cp -R ./dist/* ../Release/Windows/ClientApp/
  cp -R ./dist/* ../Release/Linux/ClientApp/
  popd || exit
}

make_linux_zip () {
  echo "make service executable and copy platform dependant README files"
  chmod +x ./Release/Linux/TimeTrackerService
  cp ./README-Linux.md ./Release/Linux/
  
  pushd ./Release/Linux/ || exit
  gitVersion=$(git describe --tags)
  tar -czf ../../Assets/TimeTracker.Linux."${gitVersion}".tar.gz *
  popd || exit
}

make_windows_zip () {
  echo "zipping assets for deployment"
  pushd ./Release/Windows/ || exit
  gitVersion=$(git describe --tags)
  zip -9 -r -q ../../Assets/TimeTracker.Windows."${gitVersion}".zip *
  popd || exit
}

make_windows_exe () {
    echo "Copy files to Docker location (we have a separate docker folder so we don't need to play with the .dockerignore files)"
    cp -r ./Release/Windows/* ./Docker/Staging/
    
    echo "Make exe installer by using docker"
    pushd Docker || exit
    docker build ./ -f dockerbuild.dockerfile -t docker-exe-installer
    popd || exit
    
    echo "create docker container so we can copy the assets"
    docker container rm docker-exe-installer --force
    docker create -ti --name docker-exe-installer docker-exe-installer /bin/ash
    docker cp docker-exe-installer:/app/ ./Assets/  
}

make_deb () {
    gitVersion=$(git describe --tags)
    gitVersion=${gitVersion//[$'\r\n']} # strip out new line chars in the gitversion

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
make_linux_zip
make_windows_zip
make_windows_exe
make_deb

BuildDuration=$[ $(date +%s) - ${BuildStartTime} ]
echo Total build time: "${BuildDuration}" seconds