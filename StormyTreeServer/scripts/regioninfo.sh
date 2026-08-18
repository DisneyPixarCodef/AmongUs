#!/usr/bin/env bash
# Generates the regionInfo.json that points Among Us at your own server.
# Usage: ./scripts/regioninfo.sh <server-ip-or-hostname> [region-name] [port]
set -euo pipefail

IP="${1:-}"
NAME="${2:-Stormy and Tree}"
PORT="${3:-22023}"

if [ -z "$IP" ]; then
    echo "usage: $0 <server-ip-or-hostname> [region-name] [port]" >&2
    exit 1
fi

OUT="${OUT:-regionInfo.json}"

cat > "$OUT" <<JSON
{
  "CurrentRegionIdx": 0,
  "Regions": [
    {
      "\$type": "StaticHttpRegionInfo, Assembly-CSharp",
      "Name": "$NAME",
      "PingServer": "$IP",
      "Servers": [
        {
          "Name": "$NAME-Master-1",
          "Ip": "http://$IP:$PORT",
          "Port": $PORT,
          "UseDtls": false
        }
      ],
      "TranslateName": 1003
    }
  ]
}
JSON

echo "wrote $OUT"
echo
echo "Android: copy it to  /sdcard/Android/data/com.innersloth.spacemafia/files/regionInfo.json"
echo "  adb push $OUT /sdcard/Android/data/com.innersloth.spacemafia/files/regionInfo.json"
echo "  (or use any file manager; then pick the '$NAME' region in the game's online menu)"
echo "Windows: %APPDATA%\\..\\LocalLow\\Innersloth\\Among Us\\regionInfo.json"
