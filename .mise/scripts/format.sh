#!/bin/bash
set -e

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}"

echo "Formatting code..."

# Format C# code
cd src
dotnet tool restore
dotnet csharpier format .
cd ..

# Format frontend code
cd src/TaskTracker.UI
npm install
npm run format
cd ../..

# Format documentation
cd docs
npm install
npm run format
cd ..

echo "Formatting complete!"
