#!/bin/bash

Root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "${Root}/docs"

pip install mkdocs mkdocs-material
mkdocs serve
