#!/bin/bash

START="$(date +%s)"

# Cleanup
rm -R Release

# Publish backend
dotnet clean
dotnet publish --configuration Release --output ./Release --runtime win-x64 --no-self-contained

# Build frontend and copy assets
pushd TaskTracker.UI
pnpm i
npm run build:prod
cp -R ./dist/* ../Release/ClientApp/
popd

DURATION=$[ $(date +%s) - ${START} ]
echo Total build time: ${DURATION} seconds