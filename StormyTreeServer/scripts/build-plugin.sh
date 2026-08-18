#!/usr/bin/env bash
# Builds the plugin and drops it into ./plugins so docker-compose picks it up.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

dotnet build "$ROOT/plugin/StormyTree.Server.csproj" -c Release -o "$ROOT/build"

mkdir -p "$ROOT/plugins"
cp "$ROOT/build/StormyTree.Server.dll" "$ROOT/plugins/"

echo "plugin -> $ROOT/plugins/StormyTree.Server.dll"
