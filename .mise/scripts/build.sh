#!/bin/bash
set -e

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}"

echo "Building TimeTracker backend and frontend..."

# Build backend
cd src/TaskTracker.API
dotnet tool restore
dotnet clean --verbosity quiet
dotnet restore --verbosity quiet
echo "Building backend..."
dotnet build --configuration Release

# Build frontend
cd ../TaskTracker.UI
npm install
echo "Building frontend..."
npm run build

cd ../..
echo "Build complete!"
