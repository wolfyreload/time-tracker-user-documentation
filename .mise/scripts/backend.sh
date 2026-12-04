#!/bin/bash
set -e

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}"

echo "Starting TimeTracker backend..."
cd src/TaskTracker.API
dotnet tool restore
dotnet run
