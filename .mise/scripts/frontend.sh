#!/bin/bash
set -e

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}"

echo "Starting TimeTracker frontend..."
cd src/TaskTracker.UI
npm install
npm start
