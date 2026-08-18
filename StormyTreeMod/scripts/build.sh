#!/usr/bin/env bash
# Builds StormyTree.dll against the assemblies in ./libs.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
LIBS="${GAME_LIBS:-$ROOT/libs}"

if [ ! -f "$LIBS/Assembly-CSharp.dll" ]; then
  echo "Missing $LIBS/Assembly-CSharp.dll - run scripts/pull-game-libs.sh first." >&2
  exit 1
fi

dotnet build "$ROOT/src/StormyTree.csproj" -c Release -p:GameLibs="$LIBS" -o "$ROOT/build"
echo "Built $ROOT/build/StormyTree.dll"
