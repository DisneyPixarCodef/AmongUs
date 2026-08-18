#!/usr/bin/env bash
# Pushes the built mod to a LemonLoader patched Among Us install and restarts the game.
set -euo pipefail

PACKAGE="${PACKAGE:-com.innersloth.spacemafia}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DLL="$ROOT/build/StormyTree.dll"
REMOTE_MODS="/sdcard/Android/data/$PACKAGE/files/Mods"

if [ ! -f "$DLL" ]; then
  echo "Build first: scripts/build.sh" >&2
  exit 1
fi

adb wait-for-device
adb shell "mkdir -p '$REMOTE_MODS'"
adb push "$DLL" "$REMOTE_MODS/StormyTree.dll"
adb shell am force-stop "$PACKAGE"
adb shell monkey -p "$PACKAGE" -c android.intent.category.LAUNCHER 1 >/dev/null
echo "Installed. Watch the log with: adb logcat -s MelonLoader"
