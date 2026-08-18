#!/usr/bin/env bash
# Generates the regionInfo.json (PC) and the amongus:// join link (Android/iOS/PC)
# that point Among Us at your own server.
#
# Usage: ./scripts/regioninfo.sh <domain> [region-name]
#   e.g. ./scripts/regioninfo.sh stormy-tree.duckdns.org "Stormy and Tree"
set -euo pipefail

DOMAIN="${1:-}"
NAME="${2:-Stormy and Tree}"
PORT="${3:-443}"

if [ -z "$DOMAIN" ]; then
    echo "usage: $0 <domain> [region-name] [https-port]" >&2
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
            "PingServer": "$DOMAIN",
            "Servers": [
                {
                    "Name": "http-1",
                    "Ip": "https://$DOMAIN",
                    "Port": $PORT,
                    "UseDtls": false
                }
            ],
            "TranslateName": 1003
        }
    ]
}
JSON

# URL-encode the region name for the deep link.
ENCODED_NAME="$(printf '%s' "$NAME" | sed 's/ /%20/g')"
LINK="amongus://init?servername=${ENCODED_NAME}&serverport=${PORT}&serverip=https%3A%2F%2F${DOMAIN}&usedtls=false"

echo "wrote $OUT"
echo
echo "Phone (easiest): open this link ON the phone, Among Us adds the region itself:"
echo "  $LINK"
echo
echo "PC alternative: copy $OUT to %USERPROFILE%\\AppData\\LocalLow\\Innersloth\\Among Us\\regionInfo.json"
echo "Android alternative: /sdcard/Android/data/com.innersloth.spacemafia/files/regionInfo.json"
echo
echo "Then in Among Us: Online -> region picker (bottom right) -> $NAME"
