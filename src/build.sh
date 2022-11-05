#!/bin/bash

BuildStartTime="$(date +%s)"

# Cleanup
rm -R Staging
rm -R Release

# Publish backend
dotnet clean
# We do a self contained release that has all the dll files for the obfuscation to work
dotnet publish --configuration Release --output ./Staging --runtime win-x64 --self-contained --verbosity quiet
# This is the normal small release that requires the .net 6 CLR environment to be installed
dotnet publish --configuration Release --output ./Release --runtime win-x64 --no-self-contained --verbosity quiet

# obscure the C# code
dotnet tool run obfuscar.console obfuscar.xml -s
cp ./Staging/temp/*.dll ./Release/ -f
rm -R ./Staging

# Build frontend and copy assets
pushd TaskTracker.UI
pnpm i
npm run build:prod
cp -R ./dist/* ../Release/ClientApp/
popd

# Zip assets
pushd Release/
gitVersion=$(git describe --tags)
zip -9 -r -q ../Assets/TaskTracker"${gitVersion}".zip *
popd

BuildDuration=$[ $(date +%s) - ${BuildStartTime} ]
echo Total build time: "${BuildDuration}" seconds