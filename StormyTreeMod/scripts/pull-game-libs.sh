#!/usr/bin/env bash
# Pulls the interop assemblies that MelonLoader generates on the phone into ./libs so the
# mod can be compiled against the exact Among Us build you are running.
#
# Prerequisites:
#   1. Among Us patched with LemonLoader (MelonLoader for Android) and launched once, so the
#      assemblies have been generated on the device.
#   2. USB debugging on, `adb devices` shows the phone.
set -euo pipefail

PACKAGE="${PACKAGE:-com.innersloth.spacemafia}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
LIBS="$ROOT/libs"
REMOTE_BASE="/sdcard/Android/data/$PACKAGE/files"

mkdir -p "$LIBS"

if ! command -v adb >/dev/null; then
  echo "adb not found. Install the Android platform tools first." >&2
  exit 1
fi

adb wait-for-device

pulled=0
for remote in \
  "$REMOTE_BASE/MelonLoader/Il2CppAssemblies" \
  "$REMOTE_BASE/melonloader/etc/managed" \
  "$REMOTE_BASE/il2cpp_assemblies"; do
  if adb shell "[ -d '$remote' ]" >/dev/null 2>&1; then
    echo "Pulling $remote"
    adb pull "$remote/." "$LIBS" >/dev/null
    pulled=1
  fi
done

if [ "$pulled" -eq 0 ]; then
  cat >&2 <<'EOF'
No generated assemblies were found on the device.
Launch the LemonLoader patched Among Us once and wait for the first start to finish
(the first launch generates them), then run this script again.
EOF
  exit 1
fi

echo "Assemblies are in $LIBS"
ls "$LIBS" | head -20
