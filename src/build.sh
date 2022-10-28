#!/bin/bash

# Cleanup
rm -R Release

# Publish backend
dotnet clean
dotnet restore
dotnet publish --configuration Release --output ./Release

# Build frontend and copy assets
pushd TaskTracker.UI
npm i
npm run build:prod
cp -R ./dist/* ../Release/ClientApp/
popd
