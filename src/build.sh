#!/bin/bash

BuildStartTime="$(date +%s)"

# Cleanup
rm -R Staging
rm -R Release

dotnet clean --verbosity quiet
echo "Creating self contained copy of the backend to obscure code"
dotnet publish --configuration Release --output ./Staging --runtime win-x64 --self-contained --verbosity quiet
echo "Creating normal version of backend that needs .net 6 installed"
dotnet publish --configuration Release --output ./Release --runtime win-x64 --no-self-contained --verbosity quiet

echo "Obscuring C# code to avoid decompiling"
dotnet tool run obfuscar.console obfuscar.xml -s
cp ./Staging/temp/*.dll ./Release/ -f
rm -R ./Staging

echo "Building frontend"
pushd TaskTracker.UI || exit
pnpm i
npm run build:prod
cp -R ./dist/* ../Release/ClientApp/
popd || exit

echo "zipping assets for deployment"
mkdir ./Assets
pushd Release/ || exit
gitVersion=$(git describe --tags)
zip -9 -r -q ../Assets/TaskTracker"${gitVersion}".zip *
popd || exit

BuildDuration=$[ $(date +%s) - ${BuildStartTime} ]
echo Total build time: "${BuildDuration}" seconds