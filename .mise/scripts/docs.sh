#!/bin/bash

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}/docs"

# mkdocs-material and mkdocs-materialx both install the `material` package and conflict
pip uninstall -y mkdocs-material
pip install properdocs mkdocs-materialx
properdocs serve
