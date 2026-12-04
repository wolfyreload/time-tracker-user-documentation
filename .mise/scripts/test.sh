#!/bin/bash
set -e

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}"

echo "Running tests..."

cd src

# Run .NET tests
dotnet test

cd ..
echo "Tests complete!"
